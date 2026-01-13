using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        
        public int? SupplierId { get; set; }
        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }
        
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.New;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime? DeliveryDate { get; set; }
        public decimal TotalAmount { get; set; }
        
        public int? CreatedById { get; set; }
        [ForeignKey("CreatedById")]
        public virtual User? CreatedBy { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        
        public bool IsPaid { get; set; } // Payment Status
        
        public bool MaterialsReady { get; set; }
        public DateTime? InstallationDate { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public virtual ICollection<OrderWindow> Windows { get; set; } = new List<OrderWindow>();
        public virtual ICollection<OrderDocument> Documents { get; set; } = new List<OrderDocument>();
        
        // Pola kompatybilności wstecz (przestarzałe)
        [NotMapped]
        public string CustomerName => "Migrated Data";
        [NotMapped]
        public string CustomerAddress => "";
        [NotMapped]
        public string CustomerPhone => "";

        public string WindowType { get; set; } = "";
        public string Measurements { get; set; } = "";
        public string GlassType { get; set; } = "";
        public string Color { get; set; } = "";
        public string AdditionalFeatures { get; set; } = "";

        public decimal AdvancePayment { get; set; }
        public bool MeasurementDone { get; set; }
        public bool ProductionDone { get; set; }
        public bool InstallationDone { get; set; }
    }

    public enum OrderStatus
    {
        New,
        MeasurementScheduled,
        InProduction,
        ReadyForInstallation,
        InstallationScheduled,
        Completed,
        Cancelled
    }
}