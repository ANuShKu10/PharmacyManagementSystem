using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;

        public SalesController(ISalesService salesService)
        {
            _salesService = salesService;
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetSalesReport()
        {
            var report = await _salesService.GetSalesReport();
            return Ok(report);
        }

        [HttpGet("report/filter")]
        public async Task<IActionResult> GetFilteredReport([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var report = await _salesService.GetFilteredReport(from, to);
            return Ok(report);
        }

        [HttpGet("report/download")]
        public async Task<IActionResult> DownloadReport()
        {
            var pdfBytes = await _salesService.GeneratePdfReport();
            return File(pdfBytes, "application/pdf", "SalesReport.pdf");
        }

        [HttpGet("report/download/filter")]
        public async Task<IActionResult> DownloadFilteredReport([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var pdfBytes = await _salesService.GenerateFilteredPdfReport(from, to);
            return File(pdfBytes, "application/pdf", $"SalesReport_{from:yyyyMMdd}_{to:yyyyMMdd}.pdf");
        }
    }
}
