using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class StockTransaction
    {
        [Key]
        public int Id { get; set; }
        
        public int ItemId { get; set; }
        [ForeignKey("ItemId")]
        public virtual InventoryItem Item { get; set; } = null!;
        
        public string TransactionType { get; set; } = "Adjustment"; // In, Out, Adjustment
        public decimal Quantity { get; set; }
        public string Reference { get; set; } = string.Empty;
        
        public int? RelatedTaskId { get; set; }
        [ForeignKey("RelatedTaskId")]
        public virtual InstallationTask? RelatedTask { get; set; }
        
        public int? RelatedOrderId { get; set; }
        [ForeignKey("RelatedOrderId")]
        public virtual Order? RelatedOrder { get; set; } // Musimy dodać tę relację w Order
        
        public int? PerformedById { get; set; }
        [ForeignKey("PerformedById")]
        public virtual User? PerformedBy { get; set; }
        
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;
    }
}
