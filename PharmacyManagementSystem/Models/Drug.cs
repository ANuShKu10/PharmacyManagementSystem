using System;
using System.Collections.Generic;

namespace PharmacyManagementSystem.Models
{
    public class Drug
    {
        public int DrugId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Foreign Key
        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        // Navigation Property
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
