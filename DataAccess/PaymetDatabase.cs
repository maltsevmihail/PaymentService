using Microsoft.EntityFrameworkCore;
using PaymentService.WebApi;

namespace PaymentService.DataAccess
{
    public class PaymentDbContext : DbContext
    {
        public DbSet<Payment> payments => Set<Payment>();
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) => Database.EnsureCreated();
    }
}
