using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class WindowItem
    {
        [Key]
        public int Id { get; set; }
        
        public int TaskId { get; set; }
        [ForeignKey("TaskId")]
        public virtual InstallationTask Task { get; set; } = null!;
        
        public string Type { get; set; } = string.Empty;
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int Quantity { get; set; }
        public string Color { get; set; } = string.Empty;
        public string GlassType { get; set; } = string.Empty;
        public string AdditionalFeatures { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        [NotMapped]
        public string WindowNotes { get; set; } = ""; // Was Notes?
        [NotMapped]
        public decimal UnitPrice { get; set; }
        [NotMapped]
        public decimal TotalPrice { get; set; }
    }
}
