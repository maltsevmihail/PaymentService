using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using PaymentService.DataAccess;

namespace PaymentService.WebApi
{
    public sealed record class CreatePaymentCommand(long orderId, decimal price) : IRequest;
    public class CreatePaymentCommandHandler(PaymentDbContext dbContext) : IRequestHandler<CreatePaymentCommand>
    {
        public async Task Handle(CreatePaymentCommand request, CancellationToken ct)
        {
            var payment = new Payment   {   orderId     = request.orderId,
                                            price       = request.price,
                                            dateCreate  = DateTime.Now,
                                            status      = false
                                        };
            await dbContext.payments.AddAsync(payment, ct);
            await dbContext.SaveChangesAsync(ct);
            return;
        }
    }
}
