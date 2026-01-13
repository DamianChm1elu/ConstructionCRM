using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public enum InstallationStatus
    {
        New,
        Measured,
        OfferSent,
        OfferAccepted,
        MaterialsOrdered,
        MaterialsReady,
        ReadyForInstallation,
        InstallationScheduled,
        InProgress,
        InstallationCompleted,
        Completed,
        Paid,
        Closed,
        Cancelled,
        MeasurementPending,
        MeasurementCompleted,
        Ordered,
        InProduction,
        Installed
    }

    public enum InstallationPriority
    {
        Low,
        Normal,
        Medium,
        High,
        Urgent,
        Critical
    }

    public class InstallationTask
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        public InstallationStatus Status { get; set; }
        public InstallationPriority Priority { get; set; }
        
        public DateTime? Deadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? ModifiedDate { get; set; }
        
        public string TaskType { get; set; } = "Installation";
        
        public int? TeamId { get; set; }
        [ForeignKey("TeamId")]
        public virtual Team? AssignedTeam { get; set; }

        public int? OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }
        
        public int? MeasurementPersonId { get; set; }
        [ForeignKey("MeasurementPersonId")]
        public virtual User? MeasurementPerson { get; set; }

        public string TaskNotes { get; set; } = string.Empty;
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        
        public virtual List<WindowItem> WindowItems { get; set; } = new List<WindowItem>();
        
        [NotMapped]
        public virtual List<WindowItem> Windows { get => WindowItems; set => WindowItems = value; }
    }
}