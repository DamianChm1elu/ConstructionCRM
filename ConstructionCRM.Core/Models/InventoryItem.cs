using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ConstructionCRM.Models
{
    public class InventoryItem : INotifyPropertyChanged
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Unit { get; set; } = "pcs";
        
        private decimal _quantity;
        public decimal Quantity 
        { 
            get => _quantity; 
            set 
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalValue));
                }
            }
        }

        public decimal MinQuantity { get; set; }
        public decimal MaxQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        
        public string Location { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public virtual ICollection<StockTransaction> Transactions { get; set; } = new List<StockTransaction>();
        
        [NotMapped]
        public decimal TotalValue => Quantity * UnitPrice;

        // Aliases for compatibility
        [NotMapped]
        public string Code { get => SKU; set => SKU = value; }
        [NotMapped]
        public decimal MinimumStock { get => MinQuantity; set => MinQuantity = value; }
        
        [NotMapped]
        public DateTime? NextRestock { get; set; } = DateTime.Now.AddDays(30);
        [NotMapped]
        public string Notes { get; set; } = "";

        public InventoryItem() { }
        public InventoryItem(string name, int quantity, string unit, string category) {
            Name = name; Quantity = quantity; Unit = unit; Category = category;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}