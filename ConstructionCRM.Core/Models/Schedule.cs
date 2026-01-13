using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Schedule
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public int AssignedToId { get; set; } 
        [ForeignKey("AssignedToId")]
        public virtual User? AssignedTo { get; set; }
        
        public string Status { get; set; } = "Scheduled";
        
        public int? TaskId { get; set; }
        [ForeignKey("TaskId")]
        public virtual InstallationTask? Task { get; set; }
        
        public int? TeamId { get; set; }
        [ForeignKey("TeamId")]
        public virtual Team? Team { get; set; }
        
        public string Location { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string ColorCode { get; set; } = "#FFFFFF";
        
        [NotMapped]
        public string InstallationTeam => Team?.Name ?? ""; 
        [NotMapped]
        public string Vehicle { get; set; } = ""; 
        [NotMapped]
        public string Address => Location;
        [NotMapped]
        public string CustomerPhone { get; set; } = "";
        [NotMapped]
        public Order? Order { get; set; } 
    }
}