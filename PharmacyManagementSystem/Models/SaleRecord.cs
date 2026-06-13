using System;

namespace PharmacyManagementSystem.Models
{
    public class SaleRecord
    {
        public int OrderId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }
}
