namespace PharmacyManagementSystem.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        // Foreign Key
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        // Foreign Key
        public int DrugId { get; set; }
        public Drug? Drug { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
}
