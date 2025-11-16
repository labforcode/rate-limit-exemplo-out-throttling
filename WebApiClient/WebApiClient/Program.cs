using System.Threading.RateLimiting;
using WebApiClient.Adapters.Interfaces;
using WebApiClient.Adapters.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RateLimiter>(_ => 
    new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
    {
        PermitLimit = 10,
        Window = TimeSpan.FromSeconds(1),
        QueueLimit = int.MaxValue,
        AutoReplenishment = true,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    })
);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpClient("Auth", client =>
{
    client.BaseAddress = new Uri("http://localhost:5191/api/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient(name: "Base", client =>
{
    client.BaseAddress = new Uri("http://localhost:5191/api/");
    client.Timeout = TimeSpan.FromSeconds(30);
});


// DI
builder.Services.AddSingleton<IBaseApi, BaseApi>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();