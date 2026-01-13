using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class OrderDocument
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        public string FileName { get; set; } = string.Empty;
        
        /// <summary>
        /// Relative path to storage folder or absolute path.
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        
        public DateTime AddedDate { get; set; } = DateTime.Now;
        
        public string AddedBy { get; set; } = string.Empty; // Username of uploader
        
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
        public string RejectionReason { get; set; } = string.Empty;
    }

    public enum DocumentStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
