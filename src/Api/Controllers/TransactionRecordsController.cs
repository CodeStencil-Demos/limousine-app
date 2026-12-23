using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionRecordsController(ITransactionRecordService transactionrecordService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TransactionRecordDto>>> GetAll()
        {
            var transactionrecords = await transactionrecordService.GetAllAsync();
            return Ok(transactionrecords);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<TransactionRecordDto>> GetById(int id)
        {
            var transactionrecord = await transactionrecordService.GetByIdAsync(id);
            if (transactionrecord == null)
            {
                return NotFound();
            }
            return Ok(transactionrecord);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<TransactionRecordDto>> Create(TransactionRecordDto transactionrecordDto)
        {
            var createdTransactionRecord = await transactionrecordService.CreateAsync(transactionrecordDto);
            return CreatedAtAction(nameof(GetById), new { id = createdTransactionRecord.TransactionRecordId }, createdTransactionRecord);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<TransactionRecordDto>> Update(int id, TransactionRecordDto transactionrecordDto)
        {
            if (id != transactionrecordDto.TransactionRecordId)
            {
                return BadRequest();
            }
            var updatedTransactionRecord = await transactionrecordService.UpdateAsync(transactionrecordDto);
            return Ok(updatedTransactionRecord);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await transactionrecordService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<TransactionRecordDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedTransactionRecords = await transactionrecordService.GetPagedAsync(parameters);
            return Ok(pagedTransactionRecords);
        }

    }
}

