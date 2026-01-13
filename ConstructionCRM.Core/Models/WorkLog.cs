using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class WorkLog
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        // Computed property for display
        [NotMapped]
        public TimeSpan Duration => (EndTime ?? DateTime.Now) - StartTime;

        public string Notes { get; set; } = string.Empty;
    }
}
