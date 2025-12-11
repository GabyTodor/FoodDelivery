using FoodDelivery.Delivery.Data;
using FoodDelivery.Delivery.Data.Repositories;
using FoodDelivery.Delivery.Domain.Repositories;
using FoodDelivery.Delivery.Domain.Workflows;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext – aceeași bază ca Billing (comunicare prin DB)
var connectionString = builder.Configuration.GetConnectionString("FoodDeliveryBilling");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'FoodDeliveryBilling' not found.");
}

builder.Services.AddDbContext<DeliveryDbContext>(options =>
    options.UseSqlServer(connectionString));

// Legăm interface-ul din Domain de implementarea din Data
builder.Services.AddScoped<
    FoodDelivery.Delivery.Domain.Repositories.IDeliveryRequestsRepository,
    FoodDelivery.Delivery.Data.Repositories.DeliveryRequestsRepository>();

builder.Services.AddScoped<CompleteDeliveryWorkflow>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();