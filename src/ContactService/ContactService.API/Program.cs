using ContactService.Application.Consumers;
using ContactService.Application.Interfaces;
using ContactService.Infrastructure.Persistence;
using ContactService.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<ContactServiceDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

// Repositories
builder.Services.AddScoped<IPersonRepository, PersonRepository>();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ContactService.Application.Features.Commands.CreatePersonCommand).Assembly));

// AutoMapper
builder.Services.AddAutoMapper(typeof(ContactService.Application.Mappings.MappingProfile).Assembly);
    
// MassTransit (RabbitMQ)
builder.Services.AddMassTransit(config =>
{
    config.AddConsumers(typeof(ReportRequestedEventConsumer).Assembly);
    config.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });
        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();