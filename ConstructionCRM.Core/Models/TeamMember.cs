using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class TeamMember
    {
        [Key]
        public int Id { get; set; }
        
        public int TeamId { get; set; }
        [ForeignKey("TeamId")]
        public virtual Team Team { get; set; } = null!;
        
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
        
        public string RoleInTeam { get; set; } = string.Empty;
        public DateTime JoinedDate { get; set; } = DateTime.Now;
    }
}
