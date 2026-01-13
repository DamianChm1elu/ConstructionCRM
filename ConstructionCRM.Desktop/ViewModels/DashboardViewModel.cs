using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Services;
using ConstructionCRM.Data;
using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Models;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly ConstructionContext _context;

        [ObservableProperty]
        private int activeOrdersCount;

        [ObservableProperty]
        private int activeTeamsCount;

        [ObservableProperty]
        private int pendingInstallationsCount;

        [ObservableProperty]
        private decimal currentMonthRevenue;

        [ObservableProperty]
        private ObservableCollection<InventoryItem> lowStockItems = new();

        [ObservableProperty]
        private ObservableCollection<InstallationTask> todayTasks = new();

        [ObservableProperty]
        private bool hasLowStockAlerts;

        [ObservableProperty]
        private int pendingDocumentsCount;

        [ObservableProperty]
        private bool hasPendingDocumentsAlert;

        public DashboardViewModel(ConstructionContext context)
        {
            _context = context;
            LoadDashboardData();
        }

        private async void LoadDashboardData()
        {
            try
            {
                ActiveTeamsCount = await _context.Teams.CountAsync(t => t.IsActive);
                ActiveOrdersCount = await _context.Orders.CountAsync(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled);
                PendingInstallationsCount = await _context.InstallationTasks.CountAsync(t => 
                    t.Status != InstallationStatus.Completed && 
                    t.Status != InstallationStatus.Cancelled &&
                    t.Status != InstallationStatus.InstallationCompleted);

                // Low Stock Logic
                var lowStock = await _context.InventoryItems
                    .Where(i => i.Quantity <= i.MinQuantity)
                    .ToListAsync();
                
                LowStockItems = new ObservableCollection<InventoryItem>(lowStock);
                LowStockItems = new ObservableCollection<InventoryItem>(lowStock);
                HasLowStockAlerts = LowStockItems.Any();

                // New Documents Alert
                PendingDocumentsCount = await _context.OrderDocuments.CountAsync(d => d.Status == DocumentStatus.Pending);
                HasPendingDocumentsAlert = PendingDocumentsCount > 0;

                // Today's Tasks
                var today = DateTime.Today;
                var todaysTasks = await _context.InstallationTasks
                    .Where(t => t.Deadline.HasValue && t.Deadline.Value.Date == today)
                    .Include(t => t.AssignedTeam) // Make sure to include related data if needed
                    .ToListAsync();
                
                TodayTasks = new ObservableCollection<InstallationTask>(todaysTasks);

                // Revenue (Simple Sum for now - paid tasks)
                CurrentMonthRevenue = await _context.InstallationTasks
                    .Where(t => t.Status == InstallationStatus.Completed || t.Status == InstallationStatus.InstallationCompleted)
                    .SumAsync(t => t.ActualCost ?? 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
            }
        }
    }
}
