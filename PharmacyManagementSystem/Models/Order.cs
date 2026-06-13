using System;
using System.Collections.Generic;

namespace PharmacyManagementSystem.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        
        // Foreign Key
        public int DoctorId { get; set; }
        public User? Doctor { get; set; }

        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        
        public int? VerifiedBy { get; set; }
        public DateTime? PickedUpDate { get; set; }

        public string? RazorpayOrderId { get; set; }
        public string? RazorpayPaymentId { get; set; }

        // Navigation Property
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
