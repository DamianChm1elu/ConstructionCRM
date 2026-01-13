using System.Windows;
using System.Windows.Controls;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using ConstructionCRM.Desktop.ViewModels;
using System.Collections.Specialized;
using System.Linq;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ConstructionCRM.Desktop.Views
{
    public partial class GpsView : UserControl
    {
        public GpsView()
        {
            InitializeComponent();
        }

        private void MainMap_Loaded(object sender, RoutedEventArgs e)
        {
            // Initialize Map
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerAndCache;
            MainMap.MapProvider = GMap.NET.MapProviders.OpenStreetMapProvider.Instance;
            MainMap.MinZoom = 2;
            MainMap.MaxZoom = 20;
            MainMap.Zoom = 13;
            MainMap.ShowCenter = false;
            
            // Set initial position (Warsaw defaults)
            MainMap.Position = new PointLatLng(52.2297, 21.0122);
            
            // Allow zoom with mouse wheel
            MainMap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            MainMap.CanDragMap = true;
            MainMap.DragButton = System.Windows.Input.MouseButton.Left;

            // Subscribe to ViewModel changes
            if (DataContext is GpsViewModel vm)
            {
                vm.Locations.CollectionChanged += Locations_CollectionChanged;
                vm.PropertyChanged += Vm_PropertyChanged; // Subscribe to Selection Changes
                UpdateMarkers(vm.Locations);
            }
        }

        private void Vm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GpsViewModel.SelectedLocation))
            {
                var vm = DataContext as GpsViewModel;
                if (vm?.SelectedLocation != null)
                {
                    // Center Map on Selected Location
                    MainMap.Position = new PointLatLng(vm.SelectedLocation.Latitude, vm.SelectedLocation.Longitude);
                    if (MainMap.Zoom < 15) MainMap.Zoom = 15; // Auto-Zoom if too far
                }
            }
        }

        private void Locations_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (DataContext is GpsViewModel vm)
            {
                UpdateMarkers(vm.Locations);
            }
        }

        private void UpdateMarkers(System.Collections.ObjectModel.ObservableCollection<ConstructionCRM.Services.GpsLocation> locations)
        {
            MainMap.Markers.Clear();

            foreach (var loc in locations)
            {
                var marker = new GMapMarker(new PointLatLng(loc.Latitude, loc.Longitude));
                
                // Customize Marker Appearance (Red Dot + Label)
                var border = new Border
                {
                    Width = 20,
                    Height = 20,
                    CornerRadius = new CornerRadius(10),
                    Background = Brushes.Red,
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(2),
                    ToolTip = $"{loc.TeamName}\nSpeed: {loc.TeamId} km/h\nUpdated: {loc.LastUpdated:HH:mm:ss}"
                };

                marker.Shape = border;
                // Center the shape
                marker.Offset = new Point(-10, -10);

                MainMap.Markers.Add(marker);
                
                // Optional: Auto-center on first marker if list is small
                if (locations.Count == 1)
                {
                    MainMap.Position = new PointLatLng(loc.Latitude, loc.Longitude);
                }
            }
        }
    }
}
