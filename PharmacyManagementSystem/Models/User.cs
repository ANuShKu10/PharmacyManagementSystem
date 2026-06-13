using System.Collections.Generic;

namespace PharmacyManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        // Navigation Property for Doctor's orders
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
