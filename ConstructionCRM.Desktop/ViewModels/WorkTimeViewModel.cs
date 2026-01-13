using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Repositories;
using ConstructionCRM.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class WorkTimeViewModel : ObservableObject
    {
        private readonly IWorkLogRepository _repository;
        private readonly AuthService _authService;
        private readonly DispatcherTimer _timer;

        [ObservableProperty] private User? currentUser;
        [ObservableProperty] private WorkLog? currentLog;
        [ObservableProperty] private bool isWorking;
        [ObservableProperty] private string timerText = "00:00:00";
        [ObservableProperty] private decimal currentMonthEarnings;
        [ObservableProperty] private double currentMonthHours;
        
        [ObservableProperty] private bool isAdminViewVisible;
        [ObservableProperty] private bool isEmployeeViewVisible; // Inverse for binding
        [ObservableProperty] private ObservableCollection<User> employees = new();
        [ObservableProperty] private User? selectedEmployee;

        [ObservableProperty] private DateTime selectedMonth = DateTime.Now;

        public ObservableCollection<WorkLog> WorkHistory { get; } = new();
        public ObservableCollection<PayrollSettlement> Settlements { get; } = new();

        public WorkTimeViewModel(IWorkLogRepository repository, AuthService authService)
        {
            _repository = repository;
            _authService = authService;
            
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            
            Initialize();
        }

        partial void OnSelectedEmployeeChanged(User? value)
        {
             if (value != null)
             {
                 _ = LoadEmployeeData(value);
             }
        }

        private async void Initialize()
        {
            CurrentUser = _authService.CurrentUser;
            if (CurrentUser == null) return;

            // Role Check for Admin View
            string r = CurrentUser.Role;
            bool isAdmin = (r == "Admin" || r == "Administrator" || r == "Manager" || r == "Kierownik");
            
            IsAdminViewVisible = isAdmin;
            IsEmployeeViewVisible = !isAdmin;

            if (IsAdminViewVisible)
            {
                // Load All Employees for Admin, but exclude Bosses (Admin/Manager)
                var users = await Task.Run(() => _authService.GetAllUsers());
                var staff = users.Where(u => u.Role != "Admin" && u.Role != "Administrator" && u.Role != "Manager" && u.Role != "Kierownik").ToList();
                Employees = new ObservableCollection<User>(staff);
            }
            else
            {
                // Load Self for Employee
                await LoadState();
            }
        }

        private async Task LoadEmployeeData(User user)
        {
            // Re-use logic but for specific user
            // 1. Load History
            await LoadHistoryForUser(user);
            // 2. Load Settlements
            await LoadSettlementsForUser(user);
        }

        private async Task LoadState()
        {
            if (CurrentUser == null) return;

            // 1. Check Active Log
            CurrentLog = await _repository.GetActiveLog(CurrentUser.Id);
            IsWorking = CurrentLog != null;

            if (IsWorking)
            {
                _timer.Start();
                UpdateTimer();
            }
            else
            {
                TimerText = "00:00:00";
                _timer.Stop();
            }

            // 2. Load History (Self)
            await LoadHistoryForUser(CurrentUser);

            // 3. Load Settlements (Self)
            await LoadSettlementsForUser(CurrentUser);
        }

        private async Task LoadHistoryForUser(User user)
        {
            var now = SelectedMonth; // Use selected month (default Now)
            var logs = await _repository.GetByUserId(user.Id, now.Month, now.Year);
            
            WorkHistory.Clear();
            double totalSeconds = 0;
            foreach (var log in logs)
            {
                WorkHistory.Add(log);
                totalSeconds += log.Duration.TotalSeconds;
            }
            
            CurrentMonthHours = Math.Round(totalSeconds / 3600.0, 2);
            CurrentMonthEarnings = (decimal)CurrentMonthHours * user.HourlyRate;
        }

        private async Task LoadSettlementsForUser(User user)
        {
            var sets = await _repository.GetSettlements(user.Id);
            Settlements.Clear();
            foreach (var s in sets) Settlements.Add(s);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateTimer();
        }

        private void UpdateTimer()
        {
            if (CurrentLog != null)
            {
                var span = DateTime.Now - CurrentLog.StartTime;
                TimerText = span.ToString(@"hh\:mm\:ss");
            }
        }

        [RelayCommand]
        private async Task StartWork()
        {
            if (IsWorking || CurrentUser == null) return;

            var newLog = new WorkLog
            {
                UserId = CurrentUser.Id,
                StartTime = DateTime.Now
            };

            await _repository.Add(newLog);
            CurrentLog = newLog;
            IsWorking = true;
            _timer.Start();
        }

        [RelayCommand]
        private async Task StopWork()
        {
            if (!IsWorking || CurrentLog == null) return;

            CurrentLog.EndTime = DateTime.Now;
            await _repository.Update(CurrentLog);
            
            IsWorking = false;
            CurrentLog = null;
            _timer.Stop();
            
            if (CurrentUser != null) await LoadHistoryForUser(CurrentUser);
        }

        [RelayCommand]
        private async Task MarkAsPaid()
        {
            if (SelectedEmployee == null) return;

            // Settle current month
            var settlement = new PayrollSettlement
            {
                UserId = SelectedEmployee.Id,
                Month = SelectedMonth.Month,
                Year = SelectedMonth.Year,
                TotalHours = CurrentMonthHours,
                TotalAmount = CurrentMonthEarnings,
                IsPaid = true,
                PaymentDate = DateTime.Now
            };

            await _repository.AddSettlement(settlement);
            await LoadSettlementsForUser(SelectedEmployee);
            MessageBox.Show($"Oznaczono jako opłacone: {CurrentMonthEarnings:C}", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
