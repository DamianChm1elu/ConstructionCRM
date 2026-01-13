using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Services;
using System.Windows;
using System.Threading.Tasks;
using System;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;
        private readonly MainViewModel _mainViewModel;
        private readonly DashboardViewModel _dashboardViewModel;

        [ObservableProperty]
        private string username = "admin";

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isRememberMe;

        [ObservableProperty]
        private bool isBusy;

        private string ConfigFile => System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "login_config.json");

        public LoginViewModel(AuthService authService, MainViewModel mainViewModel, DashboardViewModel dashboardViewModel)
        {
            _authService = authService;
            _mainViewModel = mainViewModel;
            _dashboardViewModel = dashboardViewModel;
            LoadConfig();
        }

        private void LoadConfig()
        {
            try
            {
                if (System.IO.File.Exists(ConfigFile))
                {
                    var json = System.IO.File.ReadAllText(ConfigFile);
                    // Simple parse to avoid Newtonsoft dependency if not present, or use System.Text.Json
                    // Assuming format: {"Username":"admin","Remember":true}
                     if (json.Contains("\"Remember\":true"))
                     {
                        IsRememberMe = true;
                        int userIdx = json.IndexOf("\"Username\":\"");
                        if (userIdx > 0)
                        {
                            int start = userIdx + 12;
                            int end = json.IndexOf("\"", start);
                            if (end > start)
                            {
                                Username = json.Substring(start, end - start);
                            }
                        }
                     }
                }
            }
            catch { }
        }

        private void SaveConfig()
        {
            try
            {
                if (IsRememberMe)
                {
                    string json = $"{{\"Username\":\"{Username}\",\"Remember\":true}}";
                    System.IO.File.WriteAllText(ConfigFile, json);
                }
                else
                {
                    if (System.IO.File.Exists(ConfigFile))
                         System.IO.File.Delete(ConfigFile);
                }
            }
            catch { }
        }

        [RelayCommand]
        private async Task LoginAsync(object? parameter)
        {
            string password = "";
            if (parameter is System.Windows.Controls.PasswordBox pb)
            {
                password = pb.Password;
            }

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Proszę podać login i hasło.";
                return;
            }

            IsBusy = true;
            ErrorMessage = "";

            try
            {
                var user = await Task.Run(() => _authService.Login(Username, password));

                if (user != null)
                {
                    SaveConfig();
                    _mainViewModel.NavigateTo(_dashboardViewModel);
                }
                else
                {
                    bool userExists = _authService.UserExists(Username);
                    if (userExists)
                         ErrorMessage = "Użytkownik istnieje, ale hasło niepoprawne.";
                    else
                         ErrorMessage = "Użytkownik nie istnieje w bazie.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Błąd logowania: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
