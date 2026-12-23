using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceRatesController(IServiceRateService servicerateService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ServiceRateDto>>> GetAll()
        {
            var servicerates = await servicerateService.GetAllAsync();
            return Ok(servicerates);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceRateDto>> GetById(int id)
        {
            var servicerate = await servicerateService.GetByIdAsync(id);
            if (servicerate == null)
            {
                return NotFound();
            }
            return Ok(servicerate);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ServiceRateDto>> Create(ServiceRateDto servicerateDto)
        {
            var createdServiceRate = await servicerateService.CreateAsync(servicerateDto);
            return CreatedAtAction(nameof(GetById), new { id = createdServiceRate.ServiceRateId }, createdServiceRate);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceRateDto>> Update(int id, ServiceRateDto servicerateDto)
        {
            if (id != servicerateDto.ServiceRateId)
            {
                return BadRequest();
            }
            var updatedServiceRate = await servicerateService.UpdateAsync(servicerateDto);
            return Ok(updatedServiceRate);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await servicerateService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<ServiceRateDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedServiceRates = await servicerateService.GetPagedAsync(parameters);
            return Ok(pagedServiceRates);
        }

    }
}

