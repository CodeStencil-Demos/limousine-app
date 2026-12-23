using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerReviewsController(ICustomerReviewService customerreviewService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<CustomerReviewDto>>> GetAll()
        {
            var customerreviews = await customerreviewService.GetAllAsync();
            return Ok(customerreviews);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<CustomerReviewDto>> GetById(int id)
        {
            var customerreview = await customerreviewService.GetByIdAsync(id);
            if (customerreview == null)
            {
                return NotFound();
            }
            return Ok(customerreview);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CustomerReviewDto>> Create(CustomerReviewDto customerreviewDto)
        {
            var createdCustomerReview = await customerreviewService.CreateAsync(customerreviewDto);
            return CreatedAtAction(nameof(GetById), new { id = createdCustomerReview.CustomerReviewId }, createdCustomerReview);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<CustomerReviewDto>> Update(int id, CustomerReviewDto customerreviewDto)
        {
            if (id != customerreviewDto.CustomerReviewId)
            {
                return BadRequest();
            }
            var updatedCustomerReview = await customerreviewService.UpdateAsync(customerreviewDto);
            return Ok(updatedCustomerReview);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await customerreviewService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<CustomerReviewDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedCustomerReviews = await customerreviewService.GetPagedAsync(parameters);
            return Ok(pagedCustomerReviews);
        }

    }
}

