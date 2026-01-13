using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Repositories;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Linq;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IInstallationTaskRepository _taskRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IOrderDocumentRepository _documentRepository;
        private readonly Services.OrderFileService _fileService;

        [ObservableProperty]
        private int totalOrders;

        [ObservableProperty]
        private int totalCustomers;

        [ObservableProperty]
        private int activeTasks;

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool hasPendingDocuments;

        // Detailed Report Data
        public ObservableCollection<ConstructionCRM.Models.Order> RecentOrders { get; } = new();
        public ObservableCollection<ConstructionCRM.Models.Report> RecentReports { get; } = new();
        public ObservableCollection<ConstructionCRM.Models.OrderDocument> PendingDocuments { get; } = new();

        public ReportsViewModel(IOrderRepository orderRepository, ICustomerRepository customerRepository, IInstallationTaskRepository taskRepository, IReportRepository reportRepository, IOrderDocumentRepository documentRepository, Services.OrderFileService fileService)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _taskRepository = taskRepository;
            _reportRepository = reportRepository;
            _documentRepository = documentRepository;
            _fileService = fileService;
            LoadStatsCommand.Execute(null);
        }

        // Full lists for filtering
        private System.Collections.Generic.List<ConstructionCRM.Models.Order> _allOrders = new();
        private System.Collections.Generic.List<ConstructionCRM.Models.Report> _allReports = new();

        [ObservableProperty]
        private string searchText = "";

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        [RelayCommand]
        private async Task LoadStats()
        {
            IsLoading = true;
            try
            {
                // Migration: Convert Legacy "SignedInvoice" reports to OrderDocuments
                await MigrateLegacySignedInvoices();

                // 1. Fetch data in Background Thread
                var result = await Task.Run(() =>
                {
                    var allOrdersList = _orderRepository.GetAll();
                    var customerCount = _customerRepository.GetAll().Count;
                    var activeTasksCount = _taskRepository.GetAll().Count;
                    
                    var pendingDocs = _documentRepository.GetPending();
                    var allReportsList = _reportRepository.GetAll();

                    return new 
                    {
                        Orders = allOrdersList,
                        CustomerCount = customerCount,
                        ActiveTasksCount = activeTasksCount,
                        Pending = pendingDocs,
                        Reports = allReportsList
                    };
                });

                // 2. Update UI on Main Thread
                _allOrders = result.Orders.OrderByDescending(x => x.OrderDate).Take(50).ToList();
                _allReports = result.Reports.OrderByDescending(x => x.GeneratedDate).Take(50).ToList();
                
                TotalOrders = result.Orders.Count;
                TotalCustomers = result.CustomerCount;
                ActiveTasks = result.ActiveTasksCount;

                PendingDocuments.Clear();
                foreach(var d in result.Pending) PendingDocuments.Add(d);
                
                HasPendingDocuments = PendingDocuments.Any();

                ApplyFilter();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task MigrateLegacySignedInvoices()
        {
            try
            {
                var reports = await Task.Run(() => _reportRepository.GetAll());
                var invoiceReports = reports.Where(r => r.ReportType == "SignedInvoice").ToList();

                // Migration Debug
                int migratedCount = 0;
                if (invoiceReports.Any())
                {
                     var allOrders = await Task.Run(() => _orderRepository.GetAll());
                     foreach (var report in invoiceReports)
                     {
                         string orderNumber = report.ReportName.Replace("Skan Faktury ", "").Trim();
                         var order = allOrders.FirstOrDefault(o => o.OrderNumber.Equals(orderNumber, System.StringComparison.OrdinalIgnoreCase));
                         if (order == null && int.TryParse(orderNumber, out int orderId)) order = allOrders.FirstOrDefault(o => o.Id == orderId);

                         if (order != null)
                         {
                             var newDoc = new ConstructionCRM.Models.OrderDocument
                             {
                                 OrderId = order.Id,
                                 FileName = System.IO.Path.GetFileName(report.FilePath),
                                 FilePath = report.FilePath, 
                                 AddedDate = report.GeneratedDate,
                                 AddedBy = report.GeneratedBy?.Username ?? "System (Migracja)",
                                 Status = ConstructionCRM.Models.DocumentStatus.Pending
                             };
                             _documentRepository.Add(newDoc);
                             _reportRepository.Delete(report.Id);
                             migratedCount++;
                         }
                     }
                }
                // UNCOMMENT TO DEBUG
                // System.Windows.MessageBox.Show($"Migracja Raportów: Znaleziono {invoiceReports.Count}, Przekonwertowano {migratedCount}", "Debug Migracji");
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Migration Error: {ex.Message}");
            }
        }

        private void ApplyFilter()
        {
            RecentOrders.Clear();
            RecentReports.Clear();

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                foreach(var o in _allOrders) RecentOrders.Add(o);
                foreach(var r in _allReports) RecentReports.Add(r);
            }
            else
            {
                var lower = SearchText.ToLower();
                
                var filteredOrders = _allOrders.Where(o => 
                    (o.OrderNumber?.ToLower().Contains(lower) ?? false) ||
                    (o.Customer?.FullName.ToLower().Contains(lower) ?? false)
                );

                var filteredReports = _allReports.Where(r => 
                    (r.ReportName?.ToLower().Contains(lower) ?? false) ||
                    (r.ReportType?.ToLower().Contains(lower) ?? false)
                );

                foreach(var o in filteredOrders) RecentOrders.Add(o);
                foreach(var r in filteredReports) RecentReports.Add(r);
            }
        }

        [RelayCommand]
        private void OpenReport(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
            {
                System.Windows.MessageBox.Show("Plik nie istnieje lub został przeniesiony.", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return;
            }

            try
            {
                new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo(filePath)
                    {
                        UseShellExecute = true
                    }
                }.Start();
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Nie można otworzyć pliku: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
        
        [RelayCommand]
        private void OpenOrderDocument(ConstructionCRM.Models.OrderDocument doc)
        {
            if (doc == null) return;
            try
            {
                _fileService.OpenFile(doc.FilePath);
            }
            catch (System.Exception ex)
            {
                 System.Windows.MessageBox.Show($"Nie można otworzyć pliku: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void ApproveDocument(ConstructionCRM.Models.OrderDocument doc)
        {
            if (doc == null) return;
            try
            {
                doc.Status = ConstructionCRM.Models.DocumentStatus.Approved;
                _documentRepository.Update(doc);
                PendingDocuments.Remove(doc);
                System.Windows.MessageBox.Show("Dokument zatwierdzony.", "Sukces", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                 System.Windows.MessageBox.Show($"Błąd: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void RejectDocument(ConstructionCRM.Models.OrderDocument doc)
        {
            if (doc == null) return;
            var result = System.Windows.MessageBox.Show("Czy na pewno odrzucić ten dokument? Klient zostanie powiadomiony.", "Potwierdzenie", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if(result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    doc.Status = ConstructionCRM.Models.DocumentStatus.Rejected;
                    doc.RejectionReason = "Odrzucony przez operatora"; // Could prompt for reason
                    _documentRepository.Update(doc);
                    PendingDocuments.Remove(doc);
                    System.Windows.MessageBox.Show("Dokument odrzucony.", "Info", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                     System.Windows.MessageBox.Show($"Błąd: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        [RelayCommand]
        private async Task DeleteReport(ConstructionCRM.Models.Report report)
        {
            if (report == null) return;

            var result = System.Windows.MessageBox.Show($"Czy na pewno chcesz usunąć raport: {report.ReportName}?\nOperacji nie można cofnąć.", 
                                                        "Potwierdzenie usunięcia", 
                                                        System.Windows.MessageBoxButton.YesNo, 
                                                        System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    // 1. Delete File
                    if (!string.IsNullOrWhiteSpace(report.FilePath) && System.IO.File.Exists(report.FilePath))
                    {
                        System.IO.File.Delete(report.FilePath);
                    }

                    // 2. Delete from DB
                    await Task.Run(() => _reportRepository.Delete(report.Id));

                    // 3. Remove from UI
                    RecentReports.Remove(report);
                }
                catch (System.Exception ex)
                {
                    System.Windows.MessageBox.Show($"Błąd podczas usuwania: {ex.Message}", "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
    }
}
