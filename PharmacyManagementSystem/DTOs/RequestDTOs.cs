using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Contact { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        [Required]
        public string Role { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class DrugRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
        
        [Required]
        public DateTime ExpiryDate { get; set; }
        
        [Required]
        public int SupplierId { get; set; }
    }

    public class SupplierRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string ContactPerson { get; set; } = string.Empty;
        
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string Phone { get; set; } = string.Empty;
        
        public string Address { get; set; } = string.Empty;
    }

    public class OrderRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<OrderItemRequestDto> Items { get; set; } = new List<OrderItemRequestDto>();
    }

    public class OrderItemRequestDto
    {
        [Required]
        public int DrugId { get; set; }
        
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public class DateRangeDto
    {
        [Required]
        public DateTime From { get; set; }
        
        [Required]
        public DateTime To { get; set; }
    }
}
