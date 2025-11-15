using FormService.Application.Commands;
using FormService.Application.Interfaces;
using FormService.Infrastructure.Persistence;
using FormService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers().AddJsonOptions(opts =>
{
    // Keep JSON property names as-is for payloads stored as JSON strings
    opts.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// EF Core InMemory
builder.Services.AddDbContext<FormDbContext>(options =>
    options.UseInMemoryDatabase("FormSubmissionsDb"));

// Repository and DI
builder.Services.AddScoped<IFormSubmissionRepository, FormSubmissionRepository>();

// MediatR - scans the Application assembly for handlers
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SubmitFormCommand).Assembly));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();