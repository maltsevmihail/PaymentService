using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using OrderService.WebApi;
using PaymentService.DataAccess;
using System.Reflection.Metadata;

namespace PaymentService.WebApi
{
    public sealed record class CreatePaymentCommand(long orderId, decimal price) : IRequest;
    public class CreatePaymentCommandHandler(PaymentDbContext _dbContext) : IRequestHandler<CreatePaymentCommand>
    {
        public async Task Handle(CreatePaymentCommand request, CancellationToken ct)
        {
            var payment = new Payment   {   
                                            orderId     = request.orderId,
                                            price       = request.price,
                                            dateCreate  = DateTime.Now,
                                            status      = false
                                        };
            await _dbContext.payments.AddAsync(payment, ct);
            await _dbContext.SaveChangesAsync(ct);
            return;
        }
    }

    public sealed record class PaymentQueryById(long paymentId) : IRequest<Object>;

    public class PaymentQueryByIdHandler(PaymentDbContext _dbContext) : IRequestHandler<PaymentQueryById, Object>
    {
        public async Task<Object> Handle(PaymentQueryById request, CancellationToken ct)
        {
            Object? ord = await _dbContext.payments.FindAsync(request.paymentId, ct);
            if (ord is null) return $"Order with Id:{request.paymentId} not found!";
            return ord;
        }
    }
    public sealed record class UpdatePaymentById(long paymentId, bool status) : IRequest<string>;
    public class UpdatePaymentByIdHandler(PaymentDbContext _dbContext, ProducerService _proucer) : IRequestHandler<UpdatePaymentById, string>
    {
        public async Task<string> Handle(UpdatePaymentById request, CancellationToken ct)
        {
            var res = await _dbContext.payments.FindAsync(request.paymentId, ct);
            if (res == null) return $"Payment with Id:{request.paymentId} not found!";
            res.status = request.status;
            await _dbContext.SaveChangesAsync(ct);
            await _proucer.ProduceAsync("Your order has been paid", ct);
            return "Ok";
        }
    }

}
