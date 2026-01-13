using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string ReportName { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
        
        public int GeneratedById { get; set; }
        [ForeignKey("GeneratedById")]
        public virtual User GeneratedBy { get; set; } = null!;
        
        public string Parameters { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Format { get; set; } = "PDF";
        public int RecordCount { get; set; }
    }

    public class ReportSchedule
    {
        [Key]
        public int Id { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string Frequency { get; set; } = "Monthly";
        public string Recipients { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime NextRunDate { get; set; }
        public string LastRunStatus { get; set; } = string.Empty;
        public DateTime? LastRunDate { get; set; }
    }

    public class DashboardWidget
    {
        [Key]
        public int Id { get; set; }
        public string WidgetType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Configuration { get; set; } = string.Empty;
        
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
        
        public int Position { get; set; }
        public bool IsVisible { get; set; } = true;
    }
}
