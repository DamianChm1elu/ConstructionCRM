using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class ScheduleViewModel : ObservableObject
    {
        private readonly IInstallationTaskRepository _taskRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly System.IServiceProvider _serviceProvider;
        private readonly ConstructionCRM.Services.AuthService _authService;
        private readonly ConstructionCRM.Desktop.Services.PdfService _pdfService;
        private readonly IOrderRepository _orderRepository;

        [ObservableProperty]
        private ObservableCollection<InstallationTask> tasks = new();

        private List<InstallationTask> _allTasks = new(); 

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isInstaller;

        [ObservableProperty]
        private bool canPlan;

        public ScheduleViewModel(IInstallationTaskRepository taskRepository, MainViewModel mainViewModel, System.IServiceProvider serviceProvider, ConstructionCRM.Services.AuthService authService, ConstructionCRM.Desktop.Services.PdfService pdfService, IOrderRepository orderRepository)
        {
            _taskRepository = taskRepository;
            _mainViewModel = mainViewModel;
            _serviceProvider = serviceProvider;
            _authService = authService;
            _pdfService = pdfService;
            _orderRepository = orderRepository;

            // Check Role
            var role = _authService.CurrentUser?.Role;
            IsInstaller = role == "Installer" || role == "Montażysta";
            CanPlan = !IsInstaller;
            
            // Subscribe to refresh message
            CommunityToolkit.Mvvm.Messaging.WeakReferenceMessenger.Default.Register<Messages.TaskSavedMessage>(this, (r, m) =>
            {
                LoadScheduleCommand.Execute(null);
            });

            LoadScheduleCommand.Execute(null);
        }

        private DateTime? _selectedDate = DateTime.Now;

        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (SetProperty(ref _selectedDate, value))
                {
                    FilterTasks();
                }
            }
        }

        private void FilterTasks()
        {
            if (_allTasks == null) return;

            if (SelectedDate.HasValue)
            {
                var date = SelectedDate.Value.Date;
                var filtered = _allTasks.Where(t => t.Deadline.HasValue && t.Deadline.Value.Date == date).ToList();
                Tasks = new ObservableCollection<InstallationTask>(filtered);
            }
            else
            {
                Tasks = new ObservableCollection<InstallationTask>(_allTasks);
            }
        }

        [RelayCommand]
        private async Task LoadSchedule()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _taskRepository.GetAll());
                _allTasks = data.ToList();
                FilterTasks();
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void AddTask()
        {
            if (!CanPlan) return;
            var editor = _serviceProvider.GetRequiredService<ScheduleEditorViewModel>();
            editor.SetTask(null);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private void EditTask(InstallationTask? task)
        {
            if (task == null) return;
            var editor = _serviceProvider.GetRequiredService<ScheduleEditorViewModel>();
            editor.SetTask(task);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private void OpenReport(InstallationTask? task)
        {
            if (task == null) return;

            try
            {
                // Fetch full order with details
                var fullOrder = _orderRepository.GetById(task.OrderId ?? 0);
                if (fullOrder == null) 
                {
                    System.Windows.MessageBox.Show("Nie znaleziono zamówienia powiązanego z tym zadaniem.", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    return;
                }

                var safeOrderNumber = fullOrder.OrderNumber.Replace("/", "_").Replace("\\", "_");
                var tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"Protokol_{safeOrderNumber}_{DateTime.Now.Ticks}.pdf");
                _pdfService.GenerateOrderPdf(fullOrder, tempFile);

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Błąd otwierania protokołu: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
        [RelayCommand]
        private async Task FinishTask(InstallationTask? task)
        {
            if (task == null) return;

            var result = System.Windows.MessageBox.Show(
                "Czy na pewno chcesz zakończyć to zadanie?\nSystem oznaczy również powiązane zamówienie jako Zakończone.", 
                "Potwierdzenie", 
                System.Windows.MessageBoxButton.YesNo, 
                System.Windows.MessageBoxImage.Question);

            if (result != System.Windows.MessageBoxResult.Yes) return;

            IsLoading = true;
            try 
            {
                // 1. Update Task
                task.Status = InstallationStatus.Completed;
                await Task.Run(() => _taskRepository.Update(task));

                // 2. Update Order
                if (task.OrderId.HasValue)
                {
                    var order = await Task.Run(() => _orderRepository.GetById(task.OrderId.Value));
                    if (order != null)
                    {
                        order.Status = OrderStatus.Completed;
                        order.InstallationDone = true;
                        await Task.Run(() => _orderRepository.Update(order));
                    }
                }
                
                // 3. Refresh
                await LoadSchedule();
                
                System.Windows.MessageBox.Show("Zadanie i zamówienie zostały pomyślnie zakończone.", "Sukces", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
