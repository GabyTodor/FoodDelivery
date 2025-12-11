using FoodDelivery.Ordering.Data;
using FoodDelivery.Ordering.Data.Repositories;
using FoodDelivery.Ordering.Domain.Repositories;
using FoodDelivery.Ordering.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using FoodDelivery.Ordering.API.Services;
using Polly;
using Polly.Extensions.Http;
using System.Net;


var builder = WebApplication.CreateBuilder(args);

// Typed HttpClient pentru Billing.API cu retry policy (Polly)
builder.Services.AddHttpClient<IBillingClient, BillingClient>(client =>
    {
        // ATENȚIE: portul trebuie să fie cel pe care pornește Billing.API la tine
        client.BaseAddress = new Uri("https://localhost:44326"); // sau http://localhost:5225 dacă nu folosești HTTPS
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    })
    .AddPolicyHandler(GetRetryPolicy());


// DbContext
builder.Services.AddDbContext<OrderingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderingConnection")));

// Repositories
builder.Services.AddScoped<IProductsRepository, ProductsRepository>();
builder.Services.AddScoped<ICustomersRepository, CustomersRepository>();
builder.Services.AddScoped<IOrdersRepository, OrdersRepository>();

// Workflow
builder.Services.AddScoped<PlaceOrderWorkflow>();

// HttpClient – îl vom folosi mai târziu pentru apel către Billing.API
builder.Services.AddHttpClient();

// MVC / Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FoodDelivery.Ordering.API", Version = "v1" });
});

//Console.WriteLine("Connection string: " + builder.Configuration.GetConnectionString("OrderingConnection"));

var app = builder.Build();

// Creează baza de date și tabelele dacă nu există
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderingContext>();
    db.Database.EnsureCreated(); // pentru proiect e suficient; la nevoie poți folosi db.Database.Migrate();
}


// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    // Retry de 3 ori la erori tranzitorii (5xx, timeout, HttpRequestException) cu backoff exponențial
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.InternalServerError)
        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}
