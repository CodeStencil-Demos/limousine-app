using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ViewVehicleAvailabilitiesController(IViewVehicleAvailabilityService viewvehicleavailabilityService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ViewVehicleAvailabilityDto>>> GetAll()
        {
            var viewvehicleavailabilities = await viewvehicleavailabilityService.GetAllAsync();
            return Ok(viewvehicleavailabilities);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ViewVehicleAvailabilityDto>> GetById(int id)
        {
            var viewvehicleavailability = await viewvehicleavailabilityService.GetByIdAsync(id);
            if (viewvehicleavailability == null)
            {
                return NotFound();
            }
            return Ok(viewvehicleavailability);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ViewVehicleAvailabilityDto>> Create(ViewVehicleAvailabilityDto viewvehicleavailabilityDto)
        {
            var createdViewVehicleAvailability = await viewvehicleavailabilityService.CreateAsync(viewvehicleavailabilityDto);
            return CreatedAtAction(nameof(GetById), new { id = createdViewVehicleAvailability.ViewVehicleAvailabilityId }, createdViewVehicleAvailability);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ViewVehicleAvailabilityDto>> Update(int id, ViewVehicleAvailabilityDto viewvehicleavailabilityDto)
        {
            if (id != viewvehicleavailabilityDto.ViewVehicleAvailabilityId)
            {
                return BadRequest();
            }
            var updatedViewVehicleAvailability = await viewvehicleavailabilityService.UpdateAsync(viewvehicleavailabilityDto);
            return Ok(updatedViewVehicleAvailability);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await viewvehicleavailabilityService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<ViewVehicleAvailabilityDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedViewVehicleAvailabilities = await viewvehicleavailabilityService.GetPagedAsync(parameters);
            return Ok(pagedViewVehicleAvailabilities);
        }

    }
}

