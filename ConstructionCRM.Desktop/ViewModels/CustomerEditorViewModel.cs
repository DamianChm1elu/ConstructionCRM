using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class CustomerEditorViewModel : ObservableObject
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly CustomersViewModel _customersViewModel;

        [ObservableProperty]
        private Customer customer;

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        public CustomerEditorViewModel(ICustomerRepository customerRepository, MainViewModel mainViewModel, CustomersViewModel customersViewModel)
        {
            _customerRepository = customerRepository;
            _mainViewModel = mainViewModel;
            _customersViewModel = customersViewModel;
            Customer = new Customer();
            PageTitle = "Nowy Klient";
        }

        public void SetCustomer(Customer? customer)
        {
            if (customer != null)
            {
                Customer = _customerRepository.GetById(customer.Id);
                PageTitle = $"Edycja Klienta: {Customer.FullName}";
            }
            else
            {
                Customer = new Customer 
                { 
                    CreatedDate = DateTime.Now,
                    ClientKey = _customerRepository.GenerateNextCustomerNumber()
                };
                PageTitle = "Nowy Klient";
            }
        }

        [ObservableProperty]
        private string? plainPassword;

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Customer.LastName))
            {
                MessageBox.Show("Nazwisko jest wymagane!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Password Hashing Logic
            if (!string.IsNullOrWhiteSpace(PlainPassword))
            {
                Customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(PlainPassword);
                Customer.PortalAccessEnabled = true; // Auto-enable if password is set
            }

            IsBusy = true;
            try
            {
                await Task.Run(() =>
                {
                    if (Customer.Id == 0)
                        _customerRepository.Add(Customer);
                    else
                        _customerRepository.Update(Customer);
                });

                MessageBox.Show("Klient zapisany pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                _mainViewModel.NavigateTo(_customersViewModel);
                _customersViewModel.LoadCustomersCommand.Execute(null);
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
            _mainViewModel.NavigateTo(_customersViewModel);
        }
    }
}
