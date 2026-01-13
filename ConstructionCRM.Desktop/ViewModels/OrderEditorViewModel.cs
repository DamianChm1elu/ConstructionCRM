using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class OrderEditorViewModel : ObservableObject
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly OrdersViewModel _ordersViewModel; 

        [ObservableProperty]
        private Order order;

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private OrderWindow tempWindow = new();

        // Collections for ComboBoxes
        public System.Collections.ObjectModel.ObservableCollection<Customer> Customers { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<OrderWindow> OrderWindows { get; } = new();
        public System.Collections.Generic.Dictionary<OrderStatus, string> Statuses { get; } = new()
        {
            { OrderStatus.New, "Nowe" },
            { OrderStatus.MeasurementScheduled, "Umówiono Pomiar" },
            { OrderStatus.InProduction, "W Produkcji" },
            { OrderStatus.ReadyForInstallation, "Gotowe do Montażu" },
            { OrderStatus.InstallationScheduled, "Umówiono Montaż" },
            { OrderStatus.Completed, "Zakończone" },
            { OrderStatus.Cancelled, "Anulowane" }
        };

        private readonly ConstructionCRM.Desktop.Services.PdfService _pdfService;

        // Constructor for DI
        public OrderEditorViewModel(IOrderRepository orderRepository, ICustomerRepository customerRepository, MainViewModel mainViewModel, OrdersViewModel ordersViewModel, ConstructionCRM.Desktop.Services.PdfService pdfService)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _mainViewModel = mainViewModel;
            _ordersViewModel = ordersViewModel;
            _pdfService = pdfService;
            
            Order = new Order { OrderDate = DateTime.Now, Status = OrderStatus.New };
            PageTitle = "Nowe Zamówienie";

            LoadCustomers();
        }

        [RelayCommand]
        private void GeneratePdf()
        {
            if (Order == null || Order.Windows == null) return;

            // Ensure windows are synced
            Order.Windows.Clear();
            foreach(var w in OrderWindows) Order.Windows.Add(w);

            var safeOrderNumber = Order.OrderNumber.Replace("/", "_").Replace("\\", "_");
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                FileName = $"Zamowienie_{safeOrderNumber}_{DateTime.Now:yyyyMMdd}.pdf",
                DefaultExt = ".pdf",
                Filter = "Dokumenty PDF (.pdf)|*.pdf"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _pdfService.GenerateOrderPdf(Order, dlg.FileName);
                    MessageBox.Show($"PDF wygenerowany pomyślnie:\n{dlg.FileName}", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd generowania PDF: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private void PreviewPdf()
        {
            if (Order == null || Order.Windows == null) return;

            // Ensure windows are synced
            Order.Windows.Clear();
            foreach(var w in OrderWindows) Order.Windows.Add(w);

            try
            {
                var safeOrderNumber = Order.OrderNumber.Replace("/", "_").Replace("\\", "_");
                var tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"Preview_{safeOrderNumber}_{DateTime.Now.Ticks}.pdf");
                
                _pdfService.GenerateOrderPdf(Order, tempFile);

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podglądu PDF: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCustomers()
        {
            var customers = _customerRepository.GetAll();
            Customers.Clear();
            foreach (var c in customers) Customers.Add(c);
        }

        public void SetOrder(Order? orderToEdit)
        {
            if (orderToEdit != null)
            {
                // Verify GetById includes Windows now
                Order = _orderRepository.GetById(orderToEdit.Id); 
                PageTitle = $"Edycja Zamówienia: {Order.OrderNumber}";
            }
            else
            {
                Order = new Order 
                { 
                    OrderDate = DateTime.Now, 
                    Status = OrderStatus.New,
                    OrderNumber = _orderRepository.GenerateNextOrderNumber()
                };
                PageTitle = "Nowe Zamówienie";
            }
            
            // Sync ObservableCollection
            OrderWindows.Clear();
            if (Order.Windows != null)
            {
                foreach (var w in Order.Windows) OrderWindows.Add(w);
            }
        }

        [RelayCommand]
        private void AddWindow()
        {
            if (string.IsNullOrWhiteSpace(TempWindow.Name) || TempWindow.Width <= 0 || TempWindow.Height <= 0)
            {
                MessageBox.Show("Uzupełnij nazwę i wymiary okna.", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newWindow = new OrderWindow 
            { 
                Name = TempWindow.Name,
                Width = TempWindow.Width,
                Height = TempWindow.Height,
                ProfileSystem = TempWindow.ProfileSystem,
                Color = TempWindow.Color,
                GlassType = TempWindow.GlassType,
                Quantity = TempWindow.Quantity > 0 ? TempWindow.Quantity : 1,
                OrderId = Order.Id
            };
            OrderWindows.Add(newWindow);

            // Reset Temp
            TempWindow = new OrderWindow();
        }

        [RelayCommand]
        private void RemoveWindow(OrderWindow? window)
        {
            if (window != null && OrderWindows.Contains(window))
            {
                OrderWindows.Remove(window);
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Order.OrderNumber))
            {
                MessageBox.Show("Numer zamówienia jest wymagany!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Order.CustomerId == 0)
            {
                 MessageBox.Show("Musisz wybrać klienta!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
            }

            // Sync back to Order object
            Order.Windows.Clear();
            foreach(var w in OrderWindows) Order.Windows.Add(w);

            IsBusy = true;
            try
            {
                await Task.Run(() =>
                {
                    if (Order.Id == 0)
                        _orderRepository.Add(Order);
                    else
                        _orderRepository.Update(Order);
                });

                MessageBox.Show("Zamówienie zapisane pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Return to list
                _mainViewModel.NavigateTo(_ordersViewModel);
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
            _mainViewModel.NavigateTo(_ordersViewModel);
        }
    }
}
