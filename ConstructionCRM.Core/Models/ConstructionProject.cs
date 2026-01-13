using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class ConstructionProject
    {
        [Key]
        public int Id { get; set; }
        
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; } = null!;
        
        public string ProjectName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Status { get; set; } = "Planned";
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        
        public int? ProjectManagerId { get; set; }
        [ForeignKey("ProjectManagerId")]
        public virtual User? ProjectManager { get; set; }
        
        public string ProjectType { get; set; } = string.Empty;

        public virtual ICollection<InstallationTask> Tasks { get; set; } = new List<InstallationTask>();
    }
}