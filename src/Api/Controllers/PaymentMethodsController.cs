using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.DTOs;
using Application.Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentMethodsController(IPaymentMethodService paymentmethodService) : ControllerBase
    {

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PaymentMethodDto>>> GetAll()
        {
            var paymentmethods = await paymentmethodService.GetAllAsync();
            return Ok(paymentmethods);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<PaymentMethodDto>> GetById(int id)
        {
            var paymentmethod = await paymentmethodService.GetByIdAsync(id);
            if (paymentmethod == null)
            {
                return NotFound();
            }
            return Ok(paymentmethod);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<PaymentMethodDto>> Create(PaymentMethodDto paymentmethodDto)
        {
            var createdPaymentMethod = await paymentmethodService.CreateAsync(paymentmethodDto);
            return CreatedAtAction(nameof(GetById), new { id = createdPaymentMethod.PaymentMethodId }, createdPaymentMethod);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<PaymentMethodDto>> Update(int id, PaymentMethodDto paymentmethodDto)
        {
            if (id != paymentmethodDto.PaymentMethodId)
            {
                return BadRequest();
            }
            var updatedPaymentMethod = await paymentmethodService.UpdateAsync(paymentmethodDto);
            return Ok(updatedPaymentMethod);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            await paymentmethodService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("paged")]
        [Authorize]
        public async Task<ActionResult<PaginatedResult<PaymentMethodDto>>> GetPaged([FromQuery] QueryParameters parameters)
        {
            var pagedPaymentMethods = await paymentmethodService.GetPagedAsync(parameters);
            return Ok(pagedPaymentMethods);
        }

    }
}

