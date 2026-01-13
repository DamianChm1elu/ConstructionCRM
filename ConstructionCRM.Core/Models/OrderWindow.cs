using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class OrderWindow
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        public string Name { get; set; } = string.Empty; // e.g. "Kitchen", "Living Room"
        
        public int Width { get; set; } // mm
        public int Height { get; set; } // mm
        
        public string ProfileSystem { get; set; } = string.Empty; // e.g., "Aluplast Ideal 4000"
        public string Color { get; set; } = string.Empty; // e.g., "Winchester"
        public string GlassType { get; set; } = string.Empty; // e.g., "4/16/4"
        
        public int Quantity { get; set; } = 1;

        [NotMapped]
        public string Dimensions => $"{Width} x {Height} mm";
    }
}
