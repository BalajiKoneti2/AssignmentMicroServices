using Microsoft.EntityFrameworkCore;
using Product.Webapi;
using Product.Webapi.Data;
using Product.Webapi.Models;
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
builder.Services.AddControllers();

builder.Services.AddScoped<Product.Webapi.Services.IProductService, Product.Webapi.Services.ProductService>();
builder.Services.AddScoped<Product.Webapi.Repositoris.IProductRepository, Product.Webapi.Repositoris.ProductRepository>();
builder.Services.AddScoped<Product.Webapi.Services.IBlobStorageService, Product.Webapi.Services.BlobStorageService>();

builder.Services.AddDbContext<Product.Webapi.Data.ProductDBContextClass>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.Configure<AzureBlobOptionsModel>(builder.Configuration.GetSection("AzureBlob"));

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDBContextClass>();
    await db.Database.MigrateAsync();
}

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
await Log.CloseAndFlushAsync();
