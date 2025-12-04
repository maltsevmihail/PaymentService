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
        public async Task CreatePayment([FromBody] CreatePaymentRequest request)
        {
            mediator.Send(new CreatePaymentCommand(request.orderId, request.price));
            return;
        }

        [HttpPut("updateStatus/{paymentId:long}/{statusId:bool}")]
        public Task<ActionResult> UpdatePaymentStatus(long paymentId, bool statusId)
        {
            return null;
        }

    }

    public class CreatePaymentRequest 
    {
        public long orderId {  get; set; }
        public decimal price { get; set; }
    }

}
