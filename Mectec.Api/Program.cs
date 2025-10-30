using Microsoft.EntityFrameworkCore;
using Mectec.Infrastructure.Data;
using Mectec.Core.Interfaces;
using Mectec.Infrastructure.Repositories;
using Mectec.Services.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS for frontend dev servers (adjust origins if frontend uses different ports or https)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:3000",
                "http://localhost:5173",
                "https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Database connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mectec API V1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

// Apply the specific frontend CORS policy before mapping controllers
app.UseCors("AllowFrontend");

app.MapControllers();
app.Run();
