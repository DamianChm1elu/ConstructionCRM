using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class TeamsViewModel : ObservableObject
    {
        private readonly TeamService _teamService;
        private readonly AuthService _authService;

        private readonly MainViewModel _mainViewModel;
        private readonly System.IServiceProvider _serviceProvider;

        [ObservableProperty]
        private ObservableCollection<Team> teams = new();

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool isEditAllowed;
        
        public TeamsViewModel(TeamService teamService, AuthService authService, MainViewModel mainViewModel, System.IServiceProvider serviceProvider)
        {
            _teamService = teamService;
            _authService = authService;
            _mainViewModel = mainViewModel;
            _serviceProvider = serviceProvider;
            
            var user = _authService.CurrentUser;
            // Magazynier (Warehouse) AND Montażysta (Installer) can see but not edit/delete
            if (user != null && (user.Role == "Warehouse" || user.Role == "Installer"))
            {
                IsEditAllowed = false;
            }
            else
            {
                IsEditAllowed = true;
            }

            LoadTeamsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadTeams()
        {
            IsLoading = true;
            try
            {
                var data = await Task.Run(() => _teamService.GetTeamsWithMembers());
                Teams = new ObservableCollection<Team>(data);
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void AddTeam()
        {
            var editor = _serviceProvider.GetRequiredService<TeamEditorViewModel>();
             editor.SetTeam(null);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private void EditTeam(Team? team)
        {
            if (team == null) return;
            var editor = _serviceProvider.GetRequiredService<TeamEditorViewModel>();
            editor.SetTeam(team);
            _mainViewModel.NavigateTo(editor);
        }

        [RelayCommand]
        private async Task DeleteTeam(Team? team)
        {
            if (team == null) return;

            var result = MessageBox.Show($"Czy na pewno chcesz usunąć ekipę: {team.Name}?\nOperacja jest nieodwracalna (dezaktywacja).", 
                "Potwierdzenie usuwania", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                IsLoading = true;
                try
                {
                    bool success = await Task.Run(() => _teamService.DeactivateTeam(team.Id));
                    if (success)
                    {
                         await LoadTeams();
                         MessageBox.Show("Ekipa została usunięta.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                         MessageBox.Show("Nie udało się usunąć ekipy.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }
    }
}
