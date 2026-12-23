using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatesController(IStateService stateService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<StateDto>>> GetAll()
        {
            var states = await stateService.GetAllAsync();
            return Ok(states);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<StateDto>> GetById(int id)
        {
            var state = await stateService.GetByIdAsync(id);
            if (state == null)
            {
                return NotFound();
            }
            return Ok(state);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<StateDto>> Create(StateDto stateDto)
        {
            var createdState = await stateService.CreateAsync(stateDto);
            return CreatedAtAction(nameof(GetById), new { id = createdState.StateId }, createdState);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<StateDto>> Update(int id, StateDto stateDto)
        {
            if (id != stateDto.StateId)
            {
                return BadRequest();
            }
            var updatedState = await stateService.UpdateAsync(stateDto);
            return Ok(updatedState);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await stateService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<StateDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedStates = await stateService.GetPagedAsync(parameters);
            return Ok(pagedStates);
        }

    }
}

