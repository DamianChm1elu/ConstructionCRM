using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using ConstructionCRM.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class ScheduleEditorViewModel : ObservableObject
    {
        private readonly IInstallationTaskRepository _taskRepository;
        private readonly IOrderRepository _orderRepository; // To link tasks to orders/customers
        private readonly IInventoryRepository _inventoryRepository; // Injected
        private readonly TeamService _teamService;
        private readonly MainViewModel _mainViewModel;
        private readonly ScheduleViewModel _scheduleViewModel;

        [ObservableProperty]
        private InstallationTask taskItem;

        // Binding Helper for ComboBox
        [ObservableProperty]
        private string selectedStatusString = "Oczekujące"; 

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        // Collections
        public System.Collections.ObjectModel.ObservableCollection<Team> AvailableTeams { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<Order> ActiveOrders { get; } = new(); 
        public System.Collections.Generic.List<string> Statuses { get; } = new() 
        { 
            "Oczekujące", "Zaplanowane", "W Trakcie", "Zakończone", "Anulowane"
        };
        public System.Collections.Generic.List<string> Priorities { get; } = new() 
        { 
            "Niski", "Normalny", "Wysoki", "Krytyczny"
        };

        public ScheduleEditorViewModel(IInstallationTaskRepository taskRepository, IOrderRepository orderRepository, IInventoryRepository inventoryRepository, TeamService teamService, MainViewModel mainViewModel, ScheduleViewModel scheduleViewModel)
        {
            _taskRepository = taskRepository;
            _orderRepository = orderRepository;
            _inventoryRepository = inventoryRepository;
            _teamService = teamService;
            _mainViewModel = mainViewModel;
            _scheduleViewModel = scheduleViewModel;

            TaskItem = new InstallationTask { Deadline = DateTime.Now.AddDays(1) };
            PageTitle = "Zaplanuj Nowy Montaż";

            LoadTeams();
            LoadOrders();
        }

        private void LoadTeams()
        {
            var teams = _teamService.GetAllTeams();
            AvailableTeams.Clear();
            foreach (var t in teams) AvailableTeams.Add(t);
        }

        private void DeductMaterials(InstallationTask task)
        {
            try 
            {
                // Logic: Find Order -> Count Windows -> Deduct Foam (0.5/win) + Anchors (4/win)
                if (task.OrderId.HasValue)
                {
                     var order = _orderRepository.GetById(task.OrderId.Value);
                     if (order != null && order.Windows != null)
                     {
                         int winCount = order.Windows.Sum(w => w.Quantity);
                         if (winCount > 0)
                         {
                             // Find items
                             var foams = _inventoryRepository.Search("Pianka");
                             var anchors = _inventoryRepository.Search("Kotwa");
                             
                             // Deduct Foam
                             if (foams.Any())
                             {
                                 _inventoryRepository.AdjustStock(foams.First().Id, - (decimal)(0.5 * winCount), $"Zużycie: Montaż {task.Id} ({winCount} okien)");
                             }
                             
                             // Deduct Anchors
                             if (anchors.Any())
                             {
                                 _inventoryRepository.AdjustStock(anchors.First().Id, - (4 * winCount), $"Zużycie: Montaż {task.Id} ({winCount} okien)");
                             }
                         }
                     }
                }
            } 
            catch { /* Ignore inventory errors to not block save */ }
        }

        private void LoadOrders()
        {
            // Load active orders (e.g. not completed/cancelled if possible, for now all)
            var orders = _orderRepository.GetAll();
            ActiveOrders.Clear();
            foreach (var o in orders)
            {
                // Fix: Only allow scheduling for ongoing orders
                if (o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
                {
                    ActiveOrders.Add(o);
                }
            }
        }

        [ObservableProperty]
        private Order? selectedOrder;

        partial void OnSelectedOrderChanged(Order? value)
        {
            if (value != null)
            {
                // Auto-fill logic
                TaskItem.OrderId = value.Id;
                
                if (value.Customer != null)
                {
                    TaskItem.CustomerName = value.Customer.FullName;
                    TaskItem.Address = value.Customer.Address;
                    TaskItem.Phone = value.Customer.Phone;
                    TaskItem.Email = value.Customer.Email;
                }
                else
                {
                     TaskItem.CustomerName = value.CustomerName; // Legacy fallback
                }
            }
        }

        public void SetTask(InstallationTask? task)
        {
            if (task != null)
            {
                TaskItem = _taskRepository.GetById(task.Id);
                // Try to match SelectedOrder
                if (TaskItem.OrderId.HasValue)
                {
                    // Find it in ActiveOrders
                    foreach(var o in ActiveOrders)
                    {
                        if(o.Id == TaskItem.OrderId) 
                        {
                            SelectedOrder = o;
                            break;
                        }
                    }
                }
                PageTitle = "Edycja Zadania";
            }
            else
            {
                TaskItem = new InstallationTask { Deadline = DateTime.Now.AddDays(1) };
                SelectedOrder = null;
                PageTitle = "Zaplanuj Nowy Montaż";
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(TaskItem.Title))
            {
                MessageBox.Show("Tytuł zadania jest wymagany!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TaskItem.TeamId == 0)
            {
                 MessageBox.Show("Musisz wybrać ekipę montażową!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
            }

            if (TaskItem.TeamId == 0)
            {
                 MessageBox.Show("Musisz wybrać ekipę montażową!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
            }

            // Conflict Check
            if (TaskItem.Deadline.HasValue && TaskItem.TeamId.HasValue)
            {
                 // Note: Ideally repository should support filtering, fetching all for check is temporary MVP solution
                 var allTasks = _taskRepository.GetAll(); 
                 var conflict = System.Linq.Enumerable.Any(allTasks, t => t.Id != TaskItem.Id && 
                                                  t.TeamId == TaskItem.TeamId && 
                                                  t.Deadline.HasValue && 
                                                  t.Deadline.Value.Date == TaskItem.Deadline.Value.Date);
                 
                 if (conflict)
                 {
                      var result = MessageBox.Show($"⚠️ UWAGA: Wybrana ekipa ma już inne zadanie w dniu {TaskItem.Deadline.Value:dd.MM.yyyy}.\nCzy chcesz dodać kolejne zadanie?", 
                                                   "Konflikt w Harmonogramie", 
                                                   MessageBoxButton.YesNo, 
                                                   MessageBoxImage.Warning);
                      if (result == MessageBoxResult.No) return;
                 }
            }

            IsBusy = true;
            try
            {
                // Automation: Check if completing
                bool isCompleting = SelectedStatusString == "Zakończone" || SelectedStatusString == "Zakończone (i opłacone)";
                bool wasCompleted = false;
                
                // Need to check previous status if editing
                if (TaskItem.Id != 0)
                {
                    var oldTask = _taskRepository.GetById(TaskItem.Id);
                    if (oldTask != null)
                    {
                        wasCompleted = oldTask.Status == InstallationStatus.InstallationCompleted || oldTask.Status == InstallationStatus.Completed;
                    }
                }

                // Map 'SelectedStatusString' to Enum
                // "Oczekujące", "Zaplanowane", "W Trakcie", "Zakończone", "Anulowane"
                switch (SelectedStatusString)
                {
                    case "Oczekujące": TaskItem.Status = InstallationStatus.New; break;
                    case "Zaplanowane": TaskItem.Status = InstallationStatus.InstallationScheduled; break;
                    case "W Trakcie": TaskItem.Status = InstallationStatus.InProgress; break;
                    case "Zakończone": TaskItem.Status = InstallationStatus.InstallationCompleted; break;
                    case "Anulowane": TaskItem.Status = InstallationStatus.Cancelled; break;
                    default: TaskItem.Status = InstallationStatus.New; break;
                }

                await Task.Run(() =>
                {
                    if (TaskItem.Id == 0)
                        _taskRepository.Add(TaskItem);
                    else
                        _taskRepository.Update(TaskItem);
                        
                    // Inventory Logic
                    if (isCompleting && !wasCompleted)
                    {
                        DeductMaterials(TaskItem);
                    }
                });

                MessageBox.Show("Zadanie zapisane pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Notify ScheduleViewModel to refresh
                CommunityToolkit.Mvvm.Messaging.WeakReferenceMessenger.Default.Send(new Messages.TaskSavedMessage());

                _mainViewModel.NavigateTo(_scheduleViewModel);
            }
            catch (Exception ex)
            {
                 MessageBox.Show($"Błąd zapisu: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _mainViewModel.NavigateTo(_scheduleViewModel);
        }
    }
}
