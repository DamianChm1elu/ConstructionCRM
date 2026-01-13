using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class InventoryViewModel : ObservableObject
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly MainViewModel _mainViewModel;
        private readonly System.IServiceProvider _serviceProvider;

        // Full list for filtering
        private List<InventoryItem> _allItems = new();

        [ObservableProperty]
        private ObservableCollection<InventoryItem> items = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string searchText = "";

        // Trigger filter on SearchText change
        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        [ObservableProperty]
        private bool areAdminControlsVisible;

        public InventoryViewModel(IInventoryRepository inventoryRepository, MainViewModel mainViewModel, System.IServiceProvider serviceProvider)
        {
            _inventoryRepository = inventoryRepository;
            _mainViewModel = mainViewModel;
            _serviceProvider = serviceProvider;
            
            var authService = _serviceProvider.GetRequiredService<ConstructionCRM.Services.AuthService>();
            var user = authService.CurrentUser;
            
            // Installer cannot add items or edit/delete (hides "New Item" and "Actions" col)
            if (user != null && user.Role == "Installer")
            {
                AreAdminControlsVisible = false;
            }
            else
            {
                AreAdminControlsVisible = true;
            }

            LoadInventoryCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadInventory()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _inventoryRepository.GetAll());
                _allItems = data;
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
                Items = new ObservableCollection<InventoryItem>(_allItems);
            }
            else
            {
                var lower = SearchText.ToLower();
                var filtered = _allItems.Where(i => 
                    (i.Name?.ToLower().Contains(lower) ?? false) || 
                    (i.SKU?.ToLower().Contains(lower) ?? false) ||
                    (i.Category?.ToLower().Contains(lower) ?? false)
                ).ToList();
                Items = new ObservableCollection<InventoryItem>(filtered);
            }
        }



        [RelayCommand]
        private async Task IncrementStock(InventoryItem? item)
        {
             if(item == null) return;
             item.Quantity += 1;
             await SaveItemStock(item);
        }

        [RelayCommand]
        private async Task DecrementStock(InventoryItem? item)
        {
             if(item == null) return;
             item.Quantity -= 1;
             await SaveItemStock(item);
        }

        private async Task SaveItemStock(InventoryItem item)
        {
            try 
            {
                // Update DB asynchronously
                await Task.Run(() => _inventoryRepository.Update(item));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating stock: {ex.Message}");
            }
        }

        [RelayCommand]
        private void AddItem()
        {
            var editor = _serviceProvider.GetRequiredService<InventoryEditorViewModel>();
            editor.SetItem(null);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private void EditItem(InventoryItem? item)
        {
            if (item == null) return;
            var editor = _serviceProvider.GetRequiredService<InventoryEditorViewModel>();
            editor.SetItem(item);
            _mainViewModel.NavigateTo(editor);
        }
        [RelayCommand]
        private async Task DeleteItem(InventoryItem? item)
        {
            if (item == null) return;
            var result = System.Windows.MessageBox.Show($"Czy na pewno chcesz usunąć towar: {item.Name}?", "Potwierdzenie", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
            
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await Task.Run(() => _inventoryRepository.Delete(item.Id));
                    await LoadInventory(); // Refresh list
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Błąd usuwania: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
    }
}
