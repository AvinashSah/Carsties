using AuctionService.Data;
using AuctionService.Errors;
using Mapster;
using Microsoft.EntityFrameworkCore;

TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Anything like dependency injection, database context, and other services can be added here.

builder.Services.AddControllers();
builder.Services.AddDbContext<AuctionDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Anything like middleware, exception handling, and routing can be configured here.

//app.UseAuthorization();
app.UseExceptionHandler();

app.MapControllers();
try
{
    DbInitializer.InitiallizeDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Error Initializing Database : {e.Message}");
}

app.Run();
