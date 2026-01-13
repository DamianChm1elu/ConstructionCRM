using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string VehicleType { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public decimal FuelConsumption { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime? InsuranceExpiry { get; set; }
        public DateTime? TechnicalInspectionExpiry { get; set; }
        public string Status { get; set; } = "Active";
        
        public int? AssignedToId { get; set; }
        [ForeignKey("AssignedToId")]
        public virtual User? AssignedTo { get; set; }
        
        public string Notes { get; set; } = string.Empty;

        public virtual ICollection<VehicleGPSData> GPSData { get; set; } = new List<VehicleGPSData>();
        public virtual ICollection<VehicleMaintenance> Maintenances { get; set; } = new List<VehicleMaintenance>();
    }

    public class VehicleGPSData
    {
        [Key]
        public int Id { get; set; }
        
        public int VehicleId { get; set; }
        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; } = null!;
        
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal Speed { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal FuelLevel { get; set; }
        public decimal Odometer { get; set; }
    }

    public class VehicleMaintenance
    {
        [Key]
        public int Id { get; set; }
        
        public int VehicleId { get; set; }
        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; } = null!;
        
        public string MaintenanceType { get; set; } = string.Empty;
        public DateTime MaintenanceDate { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; } = string.Empty;
        
        public int? PerformedById { get; set; }
        [ForeignKey("PerformedById")]
        public virtual User? PerformedBy { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        public DateTime NextMaintenanceDate { get; set; }
    }

    public class VehicleUsage
    {
        [Key]
        public int Id { get; set; }
        
        public int VehicleId { get; set; }
        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; } = null!;
        
        public int DriverId { get; set; }
        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; } = null!;
        
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal StartOdometer { get; set; }
        public decimal? EndOdometer { get; set; }
        public string Purpose { get; set; } = string.Empty;
        
        public int? RelatedTaskId { get; set; }
        [ForeignKey("RelatedTaskId")]
        public virtual InstallationTask? RelatedTask { get; set; }
        
        public string Notes { get; set; } = string.Empty;
    }
}
