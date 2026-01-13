using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Linq;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ConstructionCRM.Services.AuthService _authService;

        [ObservableProperty]
        private string title = "Construction CRM";

        [ObservableProperty]
        private object? currentViewModel;

        [ObservableProperty]
        private bool isSidebarVisible = false; // Sidebar hidden on login

        // Permission Properties
        [ObservableProperty] private bool isDashboardVisible; // New property
        [ObservableProperty] private bool isOrdersVisible;
        [ObservableProperty] private bool isCustomersVisible;
        [ObservableProperty] private bool isInventoryVisible;
        [ObservableProperty] private bool isScheduleVisible;
        [ObservableProperty] private bool isUsersVisible;
        [ObservableProperty] private bool isTeamsVisible;
        [ObservableProperty] private bool isChatVisible;
        [ObservableProperty] private bool isGpsVisible;

        [ObservableProperty] private bool isReportsVisible;
        [ObservableProperty] private bool isWorkTimeVisible;

        public MainViewModel(IServiceProvider serviceProvider, ConstructionCRM.Services.AuthService authService)
        {
            _serviceProvider = serviceProvider;
            _authService = authService;
        }
        
        public void UpdatePermissions()
        {
            var user = _authService.CurrentUser;
            if (user == null) return;

            var r = user.Role; // Now expects Polish names or Legacy English

            // Normalize role checking (Basic mapping)
            bool isAdmin = r == "Admin" || r == "Administrator";
            bool isManager = r == "Manager" || r == "Kierownik";
            bool isMeasurer = r == "Measurer" || r == "Pomiarowiec";
            bool isInstaller = r == "Installer" || r == "Montażysta";
            bool isWarehouse = r == "Warehouse" || r == "Magazynier";

            // Admin & Manager see everything
            if (isAdmin || isManager)
            {
                IsDashboardVisible = true;
                IsOrdersVisible = true;
                IsCustomersVisible = true;
                IsInventoryVisible = true;
                IsScheduleVisible = true;
                IsUsersVisible = true;
                IsTeamsVisible = true;
                IsChatVisible = true;
                IsGpsVisible = true;
                IsReportsVisible = true;
                IsWorkTimeVisible = true;
            }
            // Measurer (Pomiarowiec)
            else if (isMeasurer)
            {
                IsDashboardVisible = false;
                IsOrdersVisible = true;
                IsCustomersVisible = false;
                IsInventoryVisible = false;
                IsScheduleVisible = false;
                IsUsersVisible = false;
                IsTeamsVisible = false;
                IsChatVisible = true;
                IsGpsVisible = false;
                IsReportsVisible = false;
            }
            // Installer (Montażysta)
            else if (isInstaller)
            {
                IsDashboardVisible = false;
                IsOrdersVisible = false;
                IsCustomersVisible = false;
                IsInventoryVisible = true;
                IsScheduleVisible = true;
                IsUsersVisible = false;
                IsTeamsVisible = true;
                IsChatVisible = true;
                IsGpsVisible = false;
                IsReportsVisible = false;
                IsWorkTimeVisible = true;
            }
            // Warehouse (Magazynier)
            else if (isWarehouse)
            {
                IsDashboardVisible = false;
                IsOrdersVisible = false;
                IsCustomersVisible = false;
                IsInventoryVisible = true;
                IsScheduleVisible = false;
                IsUsersVisible = false;
                IsTeamsVisible = true;
                IsChatVisible = true;
                IsGpsVisible = false;
                IsReportsVisible = false;
                IsWorkTimeVisible = true;
            }
            // Fallback (e.g. Employee default)
            else
            {
                IsDashboardVisible = false;
                IsOrdersVisible = false;
                IsCustomersVisible = false;
                IsInventoryVisible = false;
                IsScheduleVisible = false;
                IsUsersVisible = false;
                IsTeamsVisible = false;
                IsChatVisible = true; // Minimum access
                IsGpsVisible = false;
                IsReportsVisible = false;
            }
        }
        
        public void NavigateTo(object viewModel)
        {
            CurrentViewModel = viewModel;
            // Show sidebar if not on Login page
            bool newSidebarState = !(viewModel is LoginViewModel);
            if (newSidebarState && !IsSidebarVisible)
            {
                // Transitioning from Login to App -> Update perms
                UpdatePermissions();
            }
            IsSidebarVisible = newSidebarState;
        }

        [RelayCommand]
        private void Navigate(string destination)
        {
            switch (destination)
            {
                case "Dashboard":
                    NavigateTo(_serviceProvider.GetRequiredService<DashboardViewModel>());
                    Title = "Dashboard";
                    break;
                case "Orders":
                    NavigateTo(_serviceProvider.GetRequiredService<OrdersViewModel>());
                    Title = "Zarządzanie Zamówieniami";
                    break;
                case "Customers":
                    NavigateTo(_serviceProvider.GetRequiredService<CustomersViewModel>());
                    Title = "Baza Klientów";
                    break;
                case "Inventory":
                    NavigateTo(_serviceProvider.GetRequiredService<InventoryViewModel>());
                    Title = "Magazyn";
                    break;
                case "Schedule":
                    NavigateTo(_serviceProvider.GetRequiredService<ScheduleViewModel>());
                    Title = "Terminarz Montaży";
                    break;
                case "Reports":
                    NavigateTo(_serviceProvider.GetRequiredService<ReportsViewModel>());
                    Title = "Raporty";
                    break;
                case "Users":
                    NavigateTo(_serviceProvider.GetRequiredService<UsersViewModel>());
                    Title = "Użytkownicy";
                    break;
                case "Teams":
                    NavigateTo(_serviceProvider.GetRequiredService<TeamsViewModel>());
                    Title = "Ekipy Montażowe";
                    break;
                case "Chat":
                    NavigateTo(_serviceProvider.GetRequiredService<ChatViewModel>());
                    Title = "Komunikator";
                    break;
                case "Gps":
                    NavigateTo(_serviceProvider.GetRequiredService<GpsViewModel>());
                    Title = "Lokalizacja GPS";
                    break;
                case "WorkTime":
                    NavigateTo(_serviceProvider.GetRequiredService<WorkTimeViewModel>());
                    Title = "Czas Pracy i Płace";
                    break;
                case "Logout":
                    _authService.Logout();
                    NavigateTo(_serviceProvider.GetRequiredService<LoginViewModel>());
                    Title = "Construction CRM";
                    break;
            }
        }

        [ObservableProperty]
        private string searchText = string.Empty;

        [RelayCommand]
        private void PerformSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return;

            var term = SearchText.Trim();
            
            // 1. Try Order Number (exact match)
            using (var scope = _serviceProvider.CreateScope())
            {
                var orderRepo = scope.ServiceProvider.GetRequiredService<ConstructionCRM.Repositories.IOrderRepository>();
                var allOrders = orderRepo.GetAll(); // Optimization: Add GetByNumber/Search to Repo later
                var order = allOrders.FirstOrDefault(o => o.OrderNumber.Equals(term, StringComparison.OrdinalIgnoreCase));
                
                if (order != null)
                {
                     var orderEditor = _serviceProvider.GetRequiredService<OrderEditorViewModel>();
                     orderEditor.SetOrder(order);
                     NavigateTo(orderEditor);
                     SearchText = "";
                     return;
                }
            }

            // 2. Try Customer Name (contains)
            using (var scope = _serviceProvider.CreateScope())
            {
                var custRepo = scope.ServiceProvider.GetRequiredService<ConstructionCRM.Repositories.ICustomerRepository>();
                var allCust = custRepo.GetAll();
                var customer = allCust.FirstOrDefault(c => c.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) || 
                                                           (c.Phone != null && c.Phone.Contains(term)));
                
                if (customer != null)
                {
                     var custEditor = _serviceProvider.GetRequiredService<CustomerEditorViewModel>();
                     custEditor.SetCustomer(customer);
                     NavigateTo(custEditor);
                     SearchText = "";
                     return;
                }
            }

            System.Windows.MessageBox.Show($"Nie znaleziono zamówienia ani klienta pasującego do: {term}", "Wyniki wyszukiwania", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
    }
}
