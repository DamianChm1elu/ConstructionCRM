using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Portal access fields
        public string? PasswordHash { get; set; }
        public string ClientKey { get; set; } = string.Empty; // Hasło do strony (stary projekt)
        public bool PortalAccessEnabled { get; set; } = false;
        public DateTime? LastPortalLogin { get; set; }

        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string CustomerType { get; set; } = "Individual"; // Individual, Business
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public int? CreatedById { get; set; }
        [ForeignKey("CreatedById")]
        public virtual User? CreatedBy { get; set; }
        
        public string Notes { get; set; } = string.Empty;

        public virtual ICollection<ConstructionProject> Projects { get; set; } = new List<ConstructionProject>();
        
        [NotMapped]
        public string Name 
        { 
            get => FullName; 
            set { /* ignore or parse */ } 
        } 
        
        [NotMapped]
        public string FullName => (string.IsNullOrEmpty(CompanyName) ? $"{FirstName} {LastName}" : $"{CompanyName} ({FirstName} {LastName})").Trim();
    }
}