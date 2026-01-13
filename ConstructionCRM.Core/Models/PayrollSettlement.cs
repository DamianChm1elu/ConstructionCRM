using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class PayrollSettlement
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public double TotalHours { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; } // TotalHours * HourlyRate

        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? MarkedMarkedBy { get; set; } // Admin who marked as paid
    }
}
