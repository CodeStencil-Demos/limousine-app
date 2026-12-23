using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LimousinesController(ILimousineService limousineService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<LimousineDto>>> GetAll()
        {
            var limousines = await limousineService.GetAllAsync();
            return Ok(limousines);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<LimousineDto>> GetById(int id)
        {
            var limousine = await limousineService.GetByIdAsync(id);
            if (limousine == null)
            {
                return NotFound();
            }
            return Ok(limousine);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<LimousineDto>> Create(LimousineDto limousineDto)
        {
            var createdLimousine = await limousineService.CreateAsync(limousineDto);
            return CreatedAtAction(nameof(GetById), new { id = createdLimousine.LimousineId }, createdLimousine);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<LimousineDto>> Update(int id, LimousineDto limousineDto)
        {
            if (id != limousineDto.LimousineId)
            {
                return BadRequest();
            }
            var updatedLimousine = await limousineService.UpdateAsync(limousineDto);
            return Ok(updatedLimousine);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await limousineService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<LimousineDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedLimousines = await limousineService.GetPagedAsync(parameters);
            return Ok(pagedLimousines);
        }

    }
}

