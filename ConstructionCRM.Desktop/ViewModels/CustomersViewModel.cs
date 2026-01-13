using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class CustomersViewModel : ObservableObject
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly System.IServiceProvider _serviceProvider;

        [ObservableProperty]
        private ObservableCollection<Customer> customers = new();

        [ObservableProperty]
        private bool isLoading;

        public CustomersViewModel(ICustomerRepository customerRepository, MainViewModel mainViewModel, System.IServiceProvider serviceProvider)
        {
            _customerRepository = customerRepository;
            _mainViewModel = mainViewModel;
            _serviceProvider = serviceProvider;
            LoadCustomersCommand.Execute(null);
        }

        // Backing store
        private System.Collections.Generic.List<Customer> _allCustomers = new();

        [ObservableProperty]
        private string searchText = "";

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        [RelayCommand]
        private async Task LoadCustomers()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _customerRepository.GetAll());
                _allCustomers = new System.Collections.Generic.List<Customer>(data);
                ApplyFilter();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Customers = new ObservableCollection<Customer>(_allCustomers);
            }
            else
            {
                var lower = SearchText.ToLower();
                var filtered = _allCustomers.Where(c => 
                    (c.Name?.ToLower().Contains(lower) ?? false) ||
                    (c.Email?.ToLower().Contains(lower) ?? false) ||
                    (c.Phone?.Contains(lower) ?? false) ||
                    (c.City?.ToLower().Contains(lower) ?? false)
                );
                Customers = new ObservableCollection<Customer>(filtered);
            }
        }

        [RelayCommand]
        private void AddCustomer()
        {
            var editor = _serviceProvider.GetRequiredService<CustomerEditorViewModel>();
            editor.SetCustomer(null);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private void EditCustomer(Customer? customer)
        {
            if (customer == null) return;
            var editor = _serviceProvider.GetRequiredService<CustomerEditorViewModel>();
            editor.SetCustomer(customer);
            _mainViewModel.NavigateTo(editor);
        }
    }
}
