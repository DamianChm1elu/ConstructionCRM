using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Linq;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class UsersViewModel : ObservableObject
    {
        private readonly AuthService _authService;
        private readonly MainViewModel _mainViewModel;

        [ObservableProperty]
        private ObservableCollection<User> users = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private string newUsername = string.Empty;
        [ObservableProperty]
        private string newPassword = string.Empty;
        [ObservableProperty]
        private string newRole = "Installer";
        [ObservableProperty]
        private string newFirstName = string.Empty;
        [ObservableProperty]
        private string newLastName = string.Empty;
        [ObservableProperty]
        private string newPhone = string.Empty;
        [ObservableProperty]
        private string newEmail = string.Empty;
        [ObservableProperty]
        private decimal newHourlyRate = 30.0m;

        public ObservableCollection<string> Roles { get; } = new ObservableCollection<string> 
        { 
            "Administrator", "Kierownik", "Montażysta", "Pomiarowiec", "Magazynier" 
        };

        [ObservableProperty]
        private bool isEditing;

        private User? _editingUser;

        // Search
        private System.Collections.Generic.List<User> _allUsers = new();
        [ObservableProperty]
        private string searchText = "";

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        public UsersViewModel(AuthService authService, MainViewModel mainViewModel)
        {
            _authService = authService;
            _mainViewModel = mainViewModel;
            LoadUsersCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadUsers()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _authService.GetAllUsers());
                _allUsers = data;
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
                Users = new ObservableCollection<User>(_allUsers);
            }
            else
            {
                var lower = SearchText.ToLower();
                var filtered = _allUsers.Where(u => 
                    u.Username.ToLower().Contains(lower) || 
                    u.FirstName.ToLower().Contains(lower) || 
                    u.LastName.ToLower().Contains(lower)
                ).ToList();
                Users = new ObservableCollection<User>(filtered);
            }
        }

        [RelayCommand]
        private async Task SaveUser()
        {
            // ... (Validation)

            // Create Mode Validation
            if (!IsEditing && string.IsNullOrWhiteSpace(NewPassword))
            {
                MessageBox.Show("Hasło jest wymagane dla nowego użytkownika!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsLoading = true;
            try
            {
                bool success = false;
                await Task.Run(() => 
                {
                    if (IsEditing && _editingUser != null)
                    {
                        // Update
                        _editingUser.Username = NewUsername;
                        _editingUser.Role = NewRole;
                        _editingUser.FirstName = NewFirstName;
                        _editingUser.LastName = NewLastName;
                        _editingUser.Phone = NewPhone;
                        _editingUser.Email = string.IsNullOrWhiteSpace(NewEmail) ? $"{NewUsername}@firma.pl" : NewEmail;
                        _editingUser.HourlyRate = NewHourlyRate;
                        
                        success = _authService.UpdateUser(_editingUser);
                        // ...
                    }
                    else
                    {
                        // Create
                        var newUser = new User 
                        { 
                            Username = NewUsername, 
                            Role = NewRole,
                            FirstName = NewFirstName,
                            LastName = NewLastName,
                            Email = string.IsNullOrWhiteSpace(NewEmail) ? $"{NewUsername}@firma.pl" : NewEmail,
                            Phone = string.IsNullOrWhiteSpace(NewPhone) ? "000-000-000" : NewPhone,
                            HourlyRate = NewHourlyRate
                        };
                        success = _authService.CreateUser(newUser, NewPassword, "Admin");
                    }
                });

                if (success)
                {
                    CancelEdit(); // Reset form
                    await LoadUsers();
                    MessageBox.Show(IsEditing ? "Użytkownik zaktualizowany." : "Użytkownik dodany pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Operacja nie powiodła się (np. nazwa zajęta).", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void EditUser(User? user)
        {
            if (user == null) return;
            _editingUser = user;
            IsEditing = true;

            NewUsername = user.Username;
            NewFirstName = user.FirstName;
            NewLastName = user.LastName;
            NewRole = user.Role;
            NewPhone = user.Phone; // Load Phone
            NewEmail = user.Email; // Load Email
            NewHourlyRate = user.HourlyRate;
            NewPassword = ""; // Clear password field
        }

        [RelayCommand]
        private void CancelEdit()
        {
            _editingUser = null;
            IsEditing = false;
            NewUsername = "";
            NewPassword = "";
            NewFirstName = "";
            NewLastName = "";
            NewPhone = ""; // Clear Phone
            NewEmail = ""; // Clear Email
            NewHourlyRate = 30.0m;
            NewRole = Roles.FirstOrDefault() ?? "Installer";
        }

        [RelayCommand]
        private async Task DeactivateUser(User? user)
        {
            if (user == null) return;
            if (MessageBox.Show($"Czy na pewno chcesz dezaktywować użytkownika {user.Username}?", "Potwierdzenie", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                await Task.Run(() => _authService.DeactivateUser(user.Id));
                await LoadUsers();
            }
        }
    }
}
