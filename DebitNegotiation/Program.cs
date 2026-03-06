using DebitNegotiation.Infrastructure.Data;
using DebitNegotiation.Presentation.Extensions;
using DebitNegotiation.Presentation.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DebitNegotiationDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline
app.UseApplicationMiddleware();
app.MapControllers();

app.Run();