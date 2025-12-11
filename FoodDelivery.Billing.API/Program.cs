using FoodDelivery.Billing.Data;
using FoodDelivery.Billing.Data.Repositories;
using FoodDelivery.Billing.Domain.Repositories;
using FoodDelivery.Billing.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<BillingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingConnection")));

// Repositories
builder.Services.AddScoped<IInvoicesRepository, InvoicesRepository>();
builder.Services.AddScoped<IDeliveryRequestsRepository, DeliveryRequestsRepository>();

// Workflow
builder.Services.AddScoped<GenerateInvoiceWorkflow>();

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FoodDelivery.Billing.API",
        Version = "v1"
    });
});

var app = builder.Build();

// Creează DB + tabele dacă nu există
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();