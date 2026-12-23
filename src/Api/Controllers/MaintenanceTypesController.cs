using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceTypesController(IMaintenanceTypeService maintenancetypeService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<MaintenanceTypeDto>>> GetAll()
        {
            var maintenancetypes = await maintenancetypeService.GetAllAsync();
            return Ok(maintenancetypes);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<MaintenanceTypeDto>> GetById(int id)
        {
            var maintenancetype = await maintenancetypeService.GetByIdAsync(id);
            if (maintenancetype == null)
            {
                return NotFound();
            }
            return Ok(maintenancetype);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<MaintenanceTypeDto>> Create(MaintenanceTypeDto maintenancetypeDto)
        {
            var createdMaintenanceType = await maintenancetypeService.CreateAsync(maintenancetypeDto);
            return CreatedAtAction(nameof(GetById), new { id = createdMaintenanceType.MaintenanceTypeId }, createdMaintenanceType);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<MaintenanceTypeDto>> Update(int id, MaintenanceTypeDto maintenancetypeDto)
        {
            if (id != maintenancetypeDto.MaintenanceTypeId)
            {
                return BadRequest();
            }
            var updatedMaintenanceType = await maintenancetypeService.UpdateAsync(maintenancetypeDto);
            return Ok(updatedMaintenanceType);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await maintenancetypeService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<MaintenanceTypeDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedMaintenanceTypes = await maintenancetypeService.GetPagedAsync(parameters);
            return Ok(pagedMaintenanceTypes);
        }

    }
}

