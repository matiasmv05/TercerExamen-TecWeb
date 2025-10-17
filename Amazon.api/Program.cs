using Amazon.Core.Interface;
using Amazon.Core.Interfaces;
using Amazon.Core.Services;
using Amazon.Infrastructure;
using Amazon.Infrastructure.Data;
using Amazon.Infrastructure.Mappings;
using Amazon.Infrastructure.Repositories;
using Amazon.Infrastructure.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

public class Program { 
public static void Main(string[] args)
{
   var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAutoMapper(typeof(MappingProfile));

        #region Configurar la BD SqlServer
        var connectionString = builder.Configuration.GetConnectionString("ConnectionSqlServer");
    builder.Services.AddDbContext<AmazonContext>(options => options.UseSqlServer(connectionString));
        #endregion

        // Inyectar las repositorys
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

        // inyectar services

        builder.Services.AddScoped<IOrderService, OrderService>();

        // Add services to the container.
        builder.Services.AddControllers().AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        }).ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        // FluentValidation
        builder.Services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ProductDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<OrderDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<GetByIdRequestValidator>();

        // Validation Service 
        builder.Services.AddScoped<IValidationService, ValidationService>();

        // Validaciones con Filters 
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        var app = builder.Build();

    // Configure the HTTP request pipeline.

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
}


