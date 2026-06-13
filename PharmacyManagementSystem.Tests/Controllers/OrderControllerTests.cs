using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PharmacyManagementSystem.Controllers;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class OrderControllerTests
    {
        private Mock<IOrderService> _mockOrderService;
        private OrderController _controller;

        [SetUp]
        public void Setup()
        {
            _mockOrderService = new Mock<IOrderService>();
            
            _controller = new OrderController(_mockOrderService.Object);

            // Mock User context
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"), // Mock doctorId/adminId
                new Claim(ClaimTypes.Role, "Doctor")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task PlaceOrder_ValidRequest_ReturnsCreated()
        {
            // Arrange
            var dto = new OrderRequestDto
            {
                Items = new List<OrderItemRequestDto>
                {
                    new OrderItemRequestDto { DrugId = 1, Quantity = 2 }
                }
            };
            var expectedOrder = new OrderDto { OrderId = 10, TotalAmount = 50 };

            _mockOrderService.Setup(s => s.PlaceOrder(1, dto)).ReturnsAsync(expectedOrder);

            // Act
            var result = await _controller.PlaceOrder(dto);

            // Assert
            var createdResult = result as CreatedAtActionResult;
            Assert.IsNotNull(createdResult);
            Assert.AreEqual(201, createdResult.StatusCode);
            Assert.AreEqual(expectedOrder, createdResult.Value);
        }

        [Test]
        public async Task VerifyOrder_ValidId_ReturnsOk()
        {
            // Arrange
            var expectedOrder = new OrderDto { OrderId = 10, Status = "Verified", VerifiedBy = 1 };
            _mockOrderService.Setup(s => s.VerifyOrder(10, 1)).ReturnsAsync(expectedOrder);

            // Act
            var result = await _controller.VerifyOrder(10);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(expectedOrder, okResult.Value);
        }
    }
}
