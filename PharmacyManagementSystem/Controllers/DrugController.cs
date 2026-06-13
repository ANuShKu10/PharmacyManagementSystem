using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; //Role based Access
using Microsoft.AspNetCore.Mvc;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrugController : ControllerBase
    {
        private readonly IDrugService _drugService; //Di

        public DrugController(IDrugService drugService)
        {
            _drugService = drugService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllDrugs()
        {
            var drugs = await _drugService.GetAllDrugs();
            return Ok(drugs);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDrugById(int id)
        {
            var drug = await _drugService.GetDrugById(id);
            return Ok(drug);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddDrug([FromBody] DrugRequestDto dto)
        {
            var drug = await _drugService.AddDrug(dto);
            return CreatedAtAction(nameof(GetDrugById), new { id = drug.DrugId }, drug);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDrug(int id, [FromBody] DrugRequestDto dto)
        {
            var drug = await _drugService.UpdateDrug(id, dto);
            return Ok(drug);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDrug(int id)
        {
            var deleted = await _drugService.DeleteDrug(id);
            if (deleted) return NoContent();
            return NotFound();
        }
    }
}
