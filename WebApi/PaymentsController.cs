using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.DataAccess;
using Pomelo.EntityFrameworkCore.MySql.Storage.Internal;
using System.Text.Json;

namespace PaymentService.WebApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{paymentId:long}")]
        public async Task<ActionResult<string>> GetPaymentInfo(long paymentId)
        {
            var res = await mediator.Send(new PaymentQueryById(paymentId));
            if (res is string) return BadRequest(res);
            (decimal price, bool status, DateTime dateCreate) = (Payment)res;

            return Ok(new { price, status, dateCreate });// JsonSerializer.Serialize(new { price, status, dateCreate }, new JsonSerializerOptions { WriteIndented = true });
        }

        [HttpPost("create")]
        public async Task CreatePayment([FromBody] CreatePaymentRequestDTO request)
        {
            await mediator.Send(new CreatePaymentCommand(request.orderId, request.price));
        }

        [HttpPut("updateStatus/{paymentId:long}/{statusId:bool}")]
        public async Task<ActionResult<string>> UpdatePaymentStatus(long paymentId, bool statusId)
        {
            var res = await mediator.Send(new UpdatePaymentById(paymentId, statusId));
            if (res == "Ok") return Ok("Payment successfully updated");
            return BadRequest(res);
        }

    }

    public class CreatePaymentRequestDTO
    {
        public long orderId {  get; set; }
        public decimal price { get; set; }
    }

}
