using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.DataAccess;

namespace PaymentService.WebApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{paymentId:long}")]
        public Task<ActionResult> GetPaymentInfo(long paymentId)
        {
            return null;
        }

        [HttpPost("create")]
        public Task<ActionResult> CreatePayment([FromBody] Payment p)
        {
            return null;
        }

        [HttpPut("updateStatus/{paymentId:long}/{statusId:bool}")]
        public Task<ActionResult> UpdatePaymentStatus(long paymentId, bool statusId)
        {
            return null;
        }

    }
}
