using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Infrastructure.Repositories;
using Infrastructure.Clients;
using Infrastructure.Interfaces;
using Application.Interfaces;
using Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Health checks and CORS
builder.Services.AddHealthChecks();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// In-memory database for persistence
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("BlockDb"));

// DI registrations
builder.Services.AddScoped<Infrastructure.Repositories.BlockchainRepository>();
builder.Services.AddScoped<Infrastructure.Interfaces.IUnitOfWork, Infrastructure.UnitOfWork>();
builder.Services.AddScoped(typeof(Infrastructure.Interfaces.IRepository<>), typeof(Infrastructure.Repositories.GenericRepository<>));
builder.Services.AddScoped<IBlockchainService, BlockchainService>();

// HttpClient for BlockCypher and typed client
builder.Services.AddHttpClient<BlockCypherClient>(c => { c.BaseAddress = new System.Uri("https://api.blockcypher.com/"); });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blockchain API V1");
        c.RoutePrefix = string.Empty; // serve swagger at app root
    });
}

// Custom middleware
app.UseMiddleware<Api.Middleware.ExceptionHandlingMiddleware>();
app.UseMiddleware<Api.Middleware.RequestLoggingMiddleware>();

app.UseCors();
app.MapHealthChecks("/health");

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
