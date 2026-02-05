using Microsoft.EntityFrameworkCore;
using Orders.Webapi;
using Orders.Webapi.Data;
using Orders.Webapi.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm} [{Level}] ({ThreadId}) {Message}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog((context, loggerConfig) =>
{
    loggerConfig.ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm} [{Level}] ({ThreadId}) {Message}{NewLine}{Exception}");
});

Serilog.Debugging.SelfLog.Enable(Console.Error);
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<IProductServiceClient, ProductServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri("http://product.webapi/");
    });
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<Orders.Webapi.Repositories.IOrdersRepository, Orders.Webapi.Repositories.OrdersRepository>();
builder.Services.AddDbContext<Orders.Webapi.Data.OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    await db.Database.MigrateAsync();
}

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
await Log.CloseAndFlushAsync();