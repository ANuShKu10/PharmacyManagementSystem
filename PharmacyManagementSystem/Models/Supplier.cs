using System.Collections.Generic;

namespace PharmacyManagementSystem.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Drug> Drugs { get; set; } = new List<Drug>();
    }
}
