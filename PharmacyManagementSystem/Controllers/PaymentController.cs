using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;
using System.Threading.Tasks;

namespace PharmacyManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Doctor")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderRepository _orderRepository;

        public PaymentController(IPaymentService paymentService, IOrderRepository orderRepository)
        {
            _paymentService = paymentService;
            _orderRepository = orderRepository;
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment([FromBody] PaymentVerificationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var order = await _orderRepository.GetById(dto.OrderId);
            if (order == null) return NotFound(new { message = "Order not found" });

            if (order.RazorpayOrderId != dto.RazorpayOrderId)
            {
                return BadRequest(new { message = "Order ID mismatch" });
            }

            bool isValid = _paymentService.VerifyPaymentSignature(dto.RazorpayOrderId, dto.RazorpayPaymentId, dto.RazorpaySignature);

            if (isValid)
            {
                order.RazorpayPaymentId = dto.RazorpayPaymentId;
                await _orderRepository.Update(order);
                return Ok(new { message = "Payment verified successfully", orderId = order.OrderId });
            }
            
            return BadRequest(new { message = "Payment verification failed" });
        }
    }
}
