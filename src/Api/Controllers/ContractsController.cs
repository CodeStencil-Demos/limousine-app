using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController(IContractService contractService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ContractDto>>> GetAll()
        {
            var contracts = await contractService.GetAllAsync();
            return Ok(contracts);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ContractDto>> GetById(int id)
        {
            var contract = await contractService.GetByIdAsync(id);
            if (contract == null)
            {
                return NotFound();
            }
            return Ok(contract);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ContractDto>> Create(ContractDto contractDto)
        {
            var createdContract = await contractService.CreateAsync(contractDto);
            return CreatedAtAction(nameof(GetById), new { id = createdContract.ContractId }, createdContract);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ContractDto>> Update(int id, ContractDto contractDto)
        {
            if (id != contractDto.ContractId)
            {
                return BadRequest();
            }
            var updatedContract = await contractService.UpdateAsync(contractDto);
            return Ok(updatedContract);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await contractService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<ContractDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedContracts = await contractService.GetPagedAsync(parameters);
            return Ok(pagedContracts);
        }

    }
}

