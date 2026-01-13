using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class InventoryEditorViewModel : ObservableObject
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly InventoryViewModel _inventoryViewModel;

        [ObservableProperty]
        private InventoryItem item;

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        public System.Collections.Generic.List<string> Units { get; } = new()
        {
            "szt", "kg", "mb", "m2", "m3", "opak", "kpl", "paleta", "karton"
        };

        public System.Collections.Generic.List<string> Categories { get; } = new()
        {
            "Okna", "Drzwi", "Bramy", "Rolety", "Parapety", "Akcesoria", "Chemia", "Montażowe", "Narzędzia", "Inne"
        };

        public InventoryEditorViewModel(IInventoryRepository inventoryRepository, MainViewModel mainViewModel, InventoryViewModel inventoryViewModel)
        {
            _inventoryRepository = inventoryRepository;
            _mainViewModel = mainViewModel;
            _inventoryViewModel = inventoryViewModel;
            Item = new InventoryItem();
            PageTitle = "Nowy Towar";
        }

        public void SetItem(InventoryItem? itemToEdit)
        {
            if (itemToEdit != null)
            {
                Item = _inventoryRepository.GetById(itemToEdit.Id);
                PageTitle = $"Edycja Towaru: {Item.Name}";
            }
            else
            {
                Item = new InventoryItem { Unit = "szt", MinQuantity = 5 }; // Defaults
                PageTitle = "Nowy Towar";
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Item.Name))
            {
                MessageBox.Show("Nazwa towaru jest wymagana!", "Błąd Walidacji", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            try
            {
                await Task.Run(() =>
                {
                    if (Item.Id == 0)
                        _inventoryRepository.Add(Item);
                    else
                        _inventoryRepository.Update(Item);
                });

                MessageBox.Show("Towar zapisany pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                _mainViewModel.NavigateTo(_inventoryViewModel);
                _inventoryViewModel.LoadInventoryCommand.Execute(null);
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
            _mainViewModel.NavigateTo(_inventoryViewModel);
        }
    }
}
