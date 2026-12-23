using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController(IAccountService accountService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll()
        {
            var accounts = await accountService.GetAllAsync();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<AccountDto>> GetById(int id)
        {
            var account = await accountService.GetByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AccountDto>> Create(AccountDto accountDto)
        {
            var createdAccount = await accountService.CreateAsync(accountDto);
            return CreatedAtAction(nameof(GetById), new { id = createdAccount.AccountId }, createdAccount);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<AccountDto>> Update(int id, AccountDto accountDto)
        {
            if (id != accountDto.AccountId)
            {
                return BadRequest();
            }
            var updatedAccount = await accountService.UpdateAsync(accountDto);
            return Ok(updatedAccount);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await accountService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<AccountDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedAccounts = await accountService.GetPagedAsync(parameters);
            return Ok(pagedAccounts);
        }

    }
}

