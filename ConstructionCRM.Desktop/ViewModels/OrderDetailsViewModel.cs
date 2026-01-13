using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class OrderDetailsViewModel : ObservableObject
    {
        private readonly MainViewModel _mainViewModel;
        private readonly OrdersViewModel _ordersViewModel;
        private readonly Repositories.IOrderDocumentRepository _documentRepository;
        private readonly Services.OrderFileService _fileService;

        [ObservableProperty]
        private Order? order;

        [ObservableProperty]
        private string pageTitle = "Szczegóły Zamówienia";

        [ObservableProperty]
        private ObservableCollection<OrderDocument> documents = new();

        public OrderDetailsViewModel(MainViewModel mainViewModel, OrdersViewModel ordersViewModel, 
            Repositories.IOrderDocumentRepository documentRepository, Services.OrderFileService fileService)
        {
            _mainViewModel = mainViewModel;
            _ordersViewModel = ordersViewModel;
            _documentRepository = documentRepository;
            _fileService = fileService;
        }

        public void SetOrder(Order order)
        {
            Order = order;
            PageTitle = $"Szczegóły Zamówienia: {order.OrderNumber} ({order.Customer?.Name})";
            LoadDocuments();
        }

        private void LoadDocuments() 
        {
            if(Order == null) return;
            var docs = _documentRepository.GetByOrderId(Order.Id);
            // Only show Approved documents in the Digital Folder view
            var approvedDocs = docs.Where(d => d.Status == DocumentStatus.Approved).ToList();
            Documents = new ObservableCollection<OrderDocument>(approvedDocs);
        }

        [RelayCommand]
        private void GoBack()
        {
            _mainViewModel.NavigateTo(_ordersViewModel);
        }
        
        [RelayCommand]
        private void AddDocument()
        {
            if (Order == null) return;
            
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Wszystkie pliki (*.*)|*.*";
            if (dlg.ShowDialog() == true) 
            {
                try 
                {
                    string fileRelativePath = _fileService.SaveFile(dlg.FileName, Order.Id);
                    
                    var newDoc = new OrderDocument
                    {
                        OrderId = Order.Id,
                        FileName = System.IO.Path.GetFileName(dlg.FileName),
                        FilePath = fileRelativePath,
                        AddedDate = DateTime.Now,
                        AddedBy = "Obecny Użytkownik",
                        Status = DocumentStatus.Approved
                    };
                    
                    _documentRepository.Add(newDoc);
                    LoadDocuments();
                }
                catch(Exception ex)
                {
                    System.Windows.MessageBox.Show($"Błąd dodawania pliku: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private void OpenDocument(OrderDocument? doc)
        {
            if(doc == null) return;
            try
            {
                _fileService.OpenFile(doc.FilePath);
            }
            catch(Exception ex)
            {
                 System.Windows.MessageBox.Show($"Nie można otworzyć pliku: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
