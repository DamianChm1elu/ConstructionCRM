using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class OrdersViewModel : ObservableObject
    {
        private readonly IOrderRepository _orderRepository;
        private readonly MainViewModel _mainViewModel; // For navigation
        private readonly System.IServiceProvider _serviceProvider;



        [ObservableProperty]
        private Order? selectedOrder;

        [ObservableProperty]
        private bool isLoading;

        public OrdersViewModel(IOrderRepository orderRepository, MainViewModel mainViewModel, System.IServiceProvider serviceProvider)
        {
            _orderRepository = orderRepository;
            _mainViewModel = mainViewModel;
            _serviceProvider = serviceProvider;
            LoadOrdersCommand.Execute(null);
        }

        [RelayCommand]
        private void AddOrder()
        {
            var editorVm = _serviceProvider.GetRequiredService<OrderEditorViewModel>();
            editorVm.SetOrder(null); // New Order
            _mainViewModel.NavigateTo(editorVm);
        }

        [RelayCommand]
        private void EditOrder(Order? order)
        {
            if (order == null) return;
            var editorVm = _serviceProvider.GetRequiredService<OrderEditorViewModel>();
            editorVm.SetOrder(order);
            _mainViewModel.NavigateTo(editorVm);
        }

        [RelayCommand]
        private void ViewDetails(Order? order)
        {
             if (order == null) return;
            var details = _serviceProvider.GetRequiredService<OrderDetailsViewModel>();
            details.SetOrder(order);
             _mainViewModel.NavigateTo(details);
        }

        // Backing store
        private System.Collections.Generic.List<Order> _allOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> activeOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> completedOrders = new();

        [ObservableProperty]
        private string searchText = "";

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        [RelayCommand]
        public async Task LoadOrders()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _orderRepository.GetAll());
                _allOrders = data;
                ApplyFilter();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFilter()
        {
            ActiveOrders.Clear();
            CompletedOrders.Clear();

            IEnumerable<Order> source = _allOrders;
            
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var lower = SearchText.ToLower();
                source = source.Where(o => 
                    (o.OrderNumber?.ToLower().Contains(lower) ?? false) ||
                    (o.Customer?.FullName?.ToLower().Contains(lower) ?? false) ||
                    (o.Customer?.Phone?.Contains(lower) ?? false)
                );
            }

            foreach(var o in source)
            {
                if (o.Status == OrderStatus.Completed || o.Status == OrderStatus.Cancelled)
                {
                    CompletedOrders.Add(o);
                }
                else
                {
                    ActiveOrders.Add(o);
                }
            }
        }
    }
}
