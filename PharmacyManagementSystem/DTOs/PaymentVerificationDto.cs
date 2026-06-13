using System.ComponentModel.DataAnnotations;

namespace PharmacyManagementSystem.DTOs
{
    public class PaymentVerificationDto
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string RazorpayOrderId { get; set; } = string.Empty;

        [Required]
        public string RazorpayPaymentId { get; set; } = string.Empty;

        [Required]
        public string RazorpaySignature { get; set; } = string.Empty;
    }
}
