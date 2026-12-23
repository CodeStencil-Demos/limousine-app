using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController(IBookingService bookingService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
        {
            var bookings = await bookingService.GetAllAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> GetById(int id)
        {
            var booking = await bookingService.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<BookingDto>> Create(BookingDto bookingDto)
        {
            var createdBooking = await bookingService.CreateAsync(bookingDto);
            return CreatedAtAction(nameof(GetById), new { id = createdBooking.BookingId }, createdBooking);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> Update(int id, BookingDto bookingDto)
        {
            if (id != bookingDto.BookingId)
            {
                return BadRequest();
            }
            var updatedBooking = await bookingService.UpdateAsync(bookingDto);
            return Ok(updatedBooking);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await bookingService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<BookingDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedBookings = await bookingService.GetPagedAsync(parameters);
            return Ok(pagedBookings);
        }

    }
}

