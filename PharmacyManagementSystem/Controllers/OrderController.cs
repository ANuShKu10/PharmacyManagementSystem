using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] OrderRequestDto dto)
        {
            var doctorId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (doctorId == 0) return Unauthorized();

            var order = await _orderService.PlaceOrder(doctorId, dto);
            return CreatedAtAction(nameof(GetOrderById), new { id = order.OrderId }, order);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrders();
            return Ok(orders);
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var doctorId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (doctorId == 0) return Unauthorized();

            var orders = await _orderService.GetDoctorOrders(doctorId);
            return Ok(orders);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderById(id);
            return Ok(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/verify")]
        public async Task<IActionResult> VerifyOrder(int id)
        {
            var adminId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var order = await _orderService.VerifyOrder(id, adminId);
            return Ok(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/pickup")]
        public async Task<IActionResult> MarkPickedUp(int id)
        {
            var order = await _orderService.MarkPickedUp(id);
            return Ok(order);
        }
    }
}
