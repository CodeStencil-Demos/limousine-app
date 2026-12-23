using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController(IDriverService driverService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<DriverDto>>> GetAll()
        {
            var drivers = await driverService.GetAllAsync();
            return Ok(drivers);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<DriverDto>> GetById(int id)
        {
            var driver = await driverService.GetByIdAsync(id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<DriverDto>> Create(DriverDto driverDto)
        {
            var createdDriver = await driverService.CreateAsync(driverDto);
            return CreatedAtAction(nameof(GetById), new { id = createdDriver.DriverId }, createdDriver);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<DriverDto>> Update(int id, DriverDto driverDto)
        {
            if (id != driverDto.DriverId)
            {
                return BadRequest();
            }
            var updatedDriver = await driverService.UpdateAsync(driverDto);
            return Ok(updatedDriver);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await driverService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<DriverDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedDrivers = await driverService.GetPagedAsync(parameters);
            return Ok(pagedDrivers);
        }

    }
}

