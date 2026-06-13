using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using PharmacyManagementSystem.Controllers;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<IAuthService> _mockAuthService;
        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            _mockAuthService = new Mock<IAuthService>();
            _controller = new AuthController(_mockAuthService.Object);
        }

        [Test]
        public async Task Register_ValidDto_ReturnsOk()
        {
            // Arrange
            var dto = new RegisterDto { Name = "Test", Email = "test@test.com", Password = "pwd", Role = "Admin" };
            var expectedUser = new UserDto { UserId = 1, Name = "Test", Email = "test@test.com", Role = "Admin" };
            
            _mockAuthService.Setup(s => s.Register(dto)).ReturnsAsync(expectedUser);

            // Act
            var result = await _controller.Register(dto);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(expectedUser, okResult.Value);
        }

        [Test]
        public async Task Login_ValidDto_ReturnsToken()
        {
            // Arrange
            var dto = new LoginDto { Email = "test@test.com", Password = "pwd" };
            var token = "mock.jwt.token";

            _mockAuthService.Setup(s => s.Login(dto)).ReturnsAsync(token);

            // Act
            var result = await _controller.Login(dto);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            
            // Checking the anonymous object { Token = token } is a bit tricky, so we use reflection or dynamic
            var responseValue = okResult.Value;
            var tokenProp = responseValue?.GetType().GetProperty("Token")?.GetValue(responseValue, null);
            
            Assert.AreEqual(token, tokenProp);
        }
    }
}
