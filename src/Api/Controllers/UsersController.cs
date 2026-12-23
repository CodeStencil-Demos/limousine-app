using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    /// <summary>
    /// Anyone can sign up. Users can read and change their own account; everything else is for administrators.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController(IUserService userService, IConfiguration configuration) : ControllerBase
    {
        private bool IsAdmin => User.IsInRole(ApiConfiguration.AdminRole);

        [HttpGet]
        [Authorize(Roles = ApiConfiguration.AdminRole)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            return Ok(await userService.GetAllAsync());
        }

        [HttpGet("paged")]
        [Authorize(Roles = ApiConfiguration.AdminRole)]
        public async Task<ActionResult<PaginatedResult<UserDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            return Ok(await userService.GetPagedAsync(parameters));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(string id)
        {
            if (!IsAdmin && !IsOwnAccount(id)) return Forbid();

            var user = await userService.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpGet("username/{username}")]
        public async Task<ActionResult<UserDto>> GetByUsername(string username)
        {
            if (!IsAdmin && !string.Equals(User.Identity?.Name, username, StringComparison.OrdinalIgnoreCase)) return Forbid();

            var user = await userService.GetByUsernameAsync(username);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<UserDto>> Create(UserDto userDto)
        {
            if (!IsAdmin && IsReservedName(userDto.Username)) return ReservedName();

            var createdUser = await userService.CreateAsync(userDto);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> Update(string id, UserDto userDto)
        {
            if (id != userDto.Id) return Problem("The user ID in the address and in the data differ.", statusCode: StatusCodes.Status400BadRequest);
            // The account being changed decides, not the name sent by the caller
            if (!IsAdmin && !IsOwnAccount(id)) return Forbid();
            if (!IsAdmin && IsReservedName(userDto.Username)) return ReservedName();

            return Ok(await userService.UpdateAsync(userDto));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = ApiConfiguration.AdminRole)]
        public async Task<ActionResult> Delete(string id)
        {
            if (IsOwnAccount(id)) return Problem("You cannot delete the account you are logged in with.", statusCode: StatusCodes.Status400BadRequest);

            await userService.DeleteAsync(id);
            return NoContent();
        }

        private bool IsOwnAccount(string id) => User.FindFirstValue(ClaimTypes.NameIdentifier) == id;

        // Nobody may sign up under the name that receives the Admin role at startup
        private bool IsReservedName(string? username) =>
            string.Equals(username?.Trim(), configuration["AdminUserName"], StringComparison.OrdinalIgnoreCase);

        private ObjectResult ReservedName() =>
            Problem("This username is reserved.", statusCode: StatusCodes.Status400BadRequest);
    }
}

