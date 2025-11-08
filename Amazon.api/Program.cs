using Amazon.Core.Interface;
using Amazon.Core.Services;
using Amazon.Infrastructure.Data;
using Amazon.Infrastructure.Filters;
using Amazon.Infrastructure.Mappings;
using Amazon.Infrastructure.Repositories;
using Amazon.Infrastructure.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

public class Program { 
public static void Main(string[] args)
{
   var builder = WebApplication.CreateBuilder(args);

        if (builder.Environment.IsDevelopment())
        {

        }

        #region Configurar la BD SqlServer
        var connectionString = builder.Configuration.GetConnectionString("ConnectionSqlServer");
    builder.Services.AddDbContext<AmazonContext>(options => options.UseSqlServer(connectionString));
        #endregion

        builder.Services.AddAutoMapper(typeof(MappingProfile));

        // Inyectar las repositorys
        builder.Services.AddTransient<IOrderService, OrderService>();
        builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
        builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        builder.Services.AddScoped<IDapperContext, DapperContext>();

        //builder.Services.AddScoped<IUserRepository, UserRepository>();
        //builder.Services.AddScoped<IProductRepository, ProductRepository>();
        //builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        //builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();



        // Add services to the container.
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<GlobalExceptionFilter>();
        }).AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        }).ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        //Configuracion de Swagger
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Backend Amazon API",
                Version = "v1",
                Description = "Documentacion de la API de Amazon - net 9",
                Contact = new()
                {
                    Name = "Equipo de Desarrollo UCB",
                    Email = "desarrollo@ucb.edu.bo"
                }
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath);
        });

        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        // FluentValidation
        builder.Services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ProductDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<OrderDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<GetByIdRequestValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<CrearOrdenRequestValidation>();
        builder.Services.AddValidatorsFromAssemblyContaining<OrderItemDtoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<PaymentDtoValidator>();





        // Validation Service 
        builder.Services.AddScoped<IValidationService, ValidationService>();


        var app = builder.Build();

        //Usar swagger

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend Social Media API v1");
                options.RoutePrefix = string.Empty;
            });
        }

        // Configure the HTTP request pipeline.

        app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
}


