using System;
using System.Collections.Generic;
using ConstructionCRM.Models;
using ConstructionCRM.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Linq; // For DistinctBy, OrderBy
using System.Threading.Tasks; // Optional

namespace ConstructionCRM.Services
{
    public class GpsLocation
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class GpsService
    {
        private readonly Microsoft.Extensions.DependencyInjection.IServiceScopeFactory _scopeFactory;

        public GpsService(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopeFactory)
        {
             _scopeFactory = scopeFactory;
        }

        public List<GpsLocation> GetTeamLocations(List<Team> activeTeams)
        {
            var locations = new List<GpsLocation>();
            
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ConstructionContext>();
                
                // Get latest GPS data for all vehicles
                // Optimization: Group by VehicleId and take first (latest)
                var latestGpsData = context.VehicleGPSData
                    .OrderByDescending(g => g.Timestamp)
                    .ToList()
                    .DistinctBy(g => g.VehicleId)
                    .ToDictionary(g => g.VehicleId);
                    
                // Mapping Teams -> Vehicles -> GPS
                // Note: We need to know which Vehicle is assigned to which Team.
                // Currently Team implementation might act as "AssignedTo" User or we link via Team members.
                // For MVP: We will simply display ALL Vehicles with GPS data + Team Name if linked, or "Vehicle {Reg}".
                
                // Actually, let's just show all active vehicles as "Teams/Units"
                // The current GPS ViewModel passes "activeTeams".
                // We should probably just return all Vehicles with GPS data.
                
                // But to keep signature:
                // We will iterate known vehicles or active entries.
                
                foreach (var entry in latestGpsData.Values)
                {
                     var vehicle = context.Vehicles.Find(entry.VehicleId);
                     string label = vehicle != null ? $"{vehicle.Make} {vehicle.Model} ({vehicle.RegistrationNumber})" : $"Vehicle #{entry.VehicleId}";
                     
                     locations.Add(new GpsLocation
                     {
                         TeamId = entry.VehicleId,
                         TeamName = label, // Use Vehicle Name as Team Name for now
                         Latitude = (double)entry.Latitude,
                         Longitude = (double)entry.Longitude,
                         LastUpdated = entry.Timestamp
                     });
                }
            }
            
            return locations;
        }
    }
}
