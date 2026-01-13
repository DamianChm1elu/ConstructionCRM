using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public int? TeamLeaderId { get; set; }
        [ForeignKey("TeamLeaderId")]
        public virtual User? TeamLeader { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        public virtual ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
        [NotMapped]
        public virtual ICollection<TeamMember> TeamMembers { get => Members; set => Members = value; }
        
        public virtual ICollection<InstallationTask> AssignedTasks { get; set; } = new List<InstallationTask>();
    }
}