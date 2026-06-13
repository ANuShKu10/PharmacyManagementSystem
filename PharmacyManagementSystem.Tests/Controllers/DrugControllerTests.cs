using System.Collections.Generic;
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
    public class DrugControllerTests
    {
        private Mock<IDrugService> _mockDrugService;
        private DrugController _controller;

        [SetUp]
        public void Setup()
        {
            _mockDrugService = new Mock<IDrugService>();
            _controller = new DrugController(_mockDrugService.Object);
        }

        [Test]
        public async Task GetAllDrugs_ReturnsOk_WithList()
        {
            // Arrange
            var fakeDrugs = new List<DrugDto>
            {
                new DrugDto { DrugId = 1, Name = "Aspirin", Quantity = 100 },
                new DrugDto { DrugId = 2, Name = "Paracetamol", Quantity = 50 }
            };
            
            _mockDrugService.Setup(s => s.GetAllDrugs()).ReturnsAsync(fakeDrugs);

            // Act
            var result = await _controller.GetAllDrugs();

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(fakeDrugs, okResult.Value);
        }

        [Test]
        public async Task AddDrug_ReturnsCreatedResponse()
        {
            // Arrange
            var dto = new DrugRequestDto { Name = "New Drug", Price = 10, Quantity = 20, SupplierId = 1 };
            var drugResp = new DrugDto { DrugId = 1, Name = "New Drug", Price = 10, Quantity = 20, SupplierName = "Supp" };
            
            _mockDrugService.Setup(s => s.AddDrug(dto)).ReturnsAsync(drugResp);

            // Act
            var result = await _controller.AddDrug(dto);

            // Assert
            var createdResult = result as CreatedAtActionResult;
            Assert.IsNotNull(createdResult);
            Assert.AreEqual(201, createdResult.StatusCode);
            Assert.AreEqual(drugResp, createdResult.Value);
            Assert.AreEqual(nameof(_controller.GetDrugById), createdResult.ActionName);
        }

        [Test]
        public async Task DeleteDrug_ReturnsNoContent_OnSuccess()
        {
            // Arrange
            _mockDrugService.Setup(s => s.DeleteDrug(1)).ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteDrug(1);

            // Assert
            var noContentResult = result as NoContentResult;
            Assert.IsNotNull(noContentResult);
            Assert.AreEqual(204, noContentResult.StatusCode);
        }

        [Test]
        public async Task DeleteDrug_ReturnsNotFound_OnFailure()
        {
            // Arrange
            _mockDrugService.Setup(s => s.DeleteDrug(99)).ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteDrug(99);

            // Assert
            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }
    }
}
