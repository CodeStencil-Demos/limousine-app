using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicingsController(IServicingService servicingService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ServicingDto>>> GetAll()
        {
            var servicings = await servicingService.GetAllAsync();
            return Ok(servicings);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ServicingDto>> GetById(int id)
        {
            var servicing = await servicingService.GetByIdAsync(id);
            if (servicing == null)
            {
                return NotFound();
            }
            return Ok(servicing);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ServicingDto>> Create(ServicingDto servicingDto)
        {
            var createdServicing = await servicingService.CreateAsync(servicingDto);
            return CreatedAtAction(nameof(GetById), new { id = createdServicing.ServicingId }, createdServicing);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ServicingDto>> Update(int id, ServicingDto servicingDto)
        {
            if (id != servicingDto.ServicingId)
            {
                return BadRequest();
            }
            var updatedServicing = await servicingService.UpdateAsync(servicingDto);
            return Ok(updatedServicing);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await servicingService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<ServicingDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedServicings = await servicingService.GetPagedAsync(parameters);
            return Ok(pagedServicings);
        }

    }
}

