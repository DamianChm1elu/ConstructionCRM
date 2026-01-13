using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Threading;
using System;
using System.Linq;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class GpsViewModel : ObservableObject
    {
        private readonly GpsService _gpsService;
        private readonly TeamService _teamService;
        private DispatcherTimer _timer;

        [ObservableProperty]
        private ObservableCollection<GpsLocation> locations = new();

        [ObservableProperty]
        private GpsLocation? selectedLocation;

        public GpsViewModel(GpsService gpsService, TeamService teamService)
        {
            _gpsService = gpsService;
            _teamService = teamService;

            // Update every 5 seconds
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += (s, e) => UpdateLocations();
            _timer.Start();

            UpdateLocations(); // Initial
        }

        private void UpdateLocations()
        {
            var teams = _teamService.GetAllTeams();
            var locs = _gpsService.GetTeamLocations(teams);
            
            Locations = new ObservableCollection<GpsLocation>(locs);
        }
        
        [RelayCommand]
        private void RefreshGps()
        {
             UpdateLocations();
        }
    }
}
