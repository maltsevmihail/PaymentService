using Microsoft.EntityFrameworkCore;
using OrderService.WebApi;
using PaymentService.DataAccess;
using PaymentService.WebApi;
using Pomelo.EntityFrameworkCore.MySql.Internal;

namespace PaymentService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddControllers();
            builder.Services.AddDbContext<PaymentDbContext>(options => options.UseMySql(connectionString, new MySqlServerVersion(MySqlServerVersion.AutoDetect(connectionString)), 
                                                                                        mysqlOption => mysqlOption.EnableRetryOnFailure()));
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            builder.Services.AddSingleton<ProducerService>();

            var app = builder.Build();

            app.MapControllers();

            app.MapGet("/", (PaymentDbContext db) => db.payments.ToList());

            app.Run();
        }
    }
}
