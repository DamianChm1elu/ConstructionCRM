using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class TeamEditorViewModel : ObservableObject
    {
        private readonly TeamService _teamService;
        private readonly AuthService _authService;
        private readonly MainViewModel _mainViewModel;
        private readonly TeamsViewModel _teamsViewModel;

        [ObservableProperty]
        private Team team;

        [ObservableProperty]
        private string pageTitle;

        [ObservableProperty]
        private bool isBusy;

        // For selecting a leader
        public ObservableCollection<User> AvailableLeaders { get; } = new();
        
        // Use a wrapper or just User for selection
        public ObservableCollection<User> AvailableInstallers { get; } = new();
        public ObservableCollection<User> SelectedMembers { get; } = new();

        public TeamEditorViewModel(TeamService teamService, AuthService authService, MainViewModel mainViewModel, TeamsViewModel teamsViewModel)
        {
            _teamService = teamService;
            _authService = authService;
            _mainViewModel = mainViewModel;
            _teamsViewModel = teamsViewModel;

            Team = new Team();
            PageTitle = "Nowa Ekipa";
            
            LoadLeaders();
        }

        private void LoadLeaders()
        {
            var installers = _authService.GetFieldStaff();
            AvailableLeaders.Clear();
            foreach (var u in installers) AvailableLeaders.Add(u);
        }

        private void LoadMembers(int teamId)
        {
            // 1. Get all potential field staff (Active, Role=Installer or Measurer)
            // Note: TeamService should now rely on AuthService.GetFieldStaff underneath or similar logic.
            // But here we accessed AuthService directly in old code. 
            // Better to use TeamService if it exposed it, but we only have GetAvailableInstallers (renamed/updated in Service).
            // Let's use AuthService directly as before but correct method.
            var allStaff = _authService.GetFieldStaff();
            
            // 2. Get current members of THIS team
            var currentTeamMembers = _teamService.GetTeamMembers(teamId);
            
            // 3. Get members of OTHER teams to exclude? 
            // Ideally we shouldn't steal members unless we want to, but let's just show all available + current
            // Actually, we should probably only show those who are NOT in another team OR are in THIS team.
            // For MVP, simplify: Show all. But usually unique membership is preferred.
            
            SelectedMembers.Clear();
            foreach (var member in currentTeamMembers)
            {
                SelectedMembers.Add(member);
            }

            AvailableInstallers.Clear();
            foreach (var staff in allStaff)
            {
                // If not already selected
                if (!SelectedMembers.Any(sm => sm.Id == staff.Id))
                {
                    AvailableInstallers.Add(staff);
                }
            }
        }

        [RelayCommand]
        private void AddMember(User? user)
        {
            if (user == null) return;
            AvailableInstallers.Remove(user);
            SelectedMembers.Add(user);
        }

        [RelayCommand]
        private void RemoveMember(User? user)
        {
            if (user == null) return;
            SelectedMembers.Remove(user);
            AvailableInstallers.Add(user);
        }

        public void SetTeam(Team? teamToEdit)
        {
            if (teamToEdit != null)
            {
                Team = new Team 
                { 
                    Id = teamToEdit.Id, 
                    Name = teamToEdit.Name, 
                    Description = teamToEdit.Description,
                    TeamLeaderId = teamToEdit.TeamLeaderId 
                };
                PageTitle = $"Edycja Ekipy: {Team.Name}";
                LoadMembers(Team.Id);
            }
            else
            {
                Team = new Team();
                PageTitle = "Nowa Ekipa";
                LoadMembers(0); // Load available
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Team.Name))
            {
                MessageBox.Show("Nazwa ekipy jest wymagana!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            try
            {
                int newTeamId = 0;
                await Task.Run(() =>
                {
                    int? leaderId = Team.TeamLeaderId;
                    // If ID is 0, it means "none selected" -> null
                    if (leaderId == 0) leaderId = null;

                    if (Team.Id == 0)
                    {
                        // Create
                       var created = _teamService.CreateTeam(Team.Name, Team.Description, leaderId);
                       newTeamId = created.Id;
                    }
                    else
                    {
                        // Update
                         _teamService.UpdateTeam(Team.Id, Team.Name, Team.Description, leaderId);
                         newTeamId = Team.Id;
                    }
                    
                    // Update Members
                    var memberIds = SelectedMembers.Select(u => u.Id).ToList();
                    _teamService.UpdateTeamMembers(newTeamId, memberIds);
                });

                MessageBox.Show("Ekipa zapisana pomyślnie.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                _mainViewModel.NavigateTo(_teamsViewModel);
                _teamsViewModel.LoadTeamsCommand.Execute(null);
            }
             catch (System.Exception ex)
            {
                var msg = ex.Message;
                if (ex.InnerException != null)
                {
                    msg += $"\n\nSzczegóły: {ex.InnerException.Message}";
                }
                MessageBox.Show($"Błąd zapisu: {msg}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _mainViewModel.NavigateTo(_teamsViewModel);
        }
    }
}
