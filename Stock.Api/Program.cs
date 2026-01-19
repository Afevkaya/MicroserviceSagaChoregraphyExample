using MassTransit;
using MongoDB.Driver;
using Shared;
using Stock.Api.Consumers;
using Stock.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<OrderCreatedEventConsumer>();
    configurator.AddConsumer<PaymentFailedEventConsumer>();
    configurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq"]);
        cfg.ReceiveEndpoint(RabbitMqSettings.Stock_OrderCreatedEventQueue, 
            e => e.ConfigureConsumer<OrderCreatedEventConsumer>(context));
        cfg.ReceiveEndpoint(RabbitMqSettings.Stock_PaymentFailedEventQueue, e => e.ConfigureConsumer<PaymentFailedEventConsumer>(context));
    });
});
builder.Services.AddSingleton<MongoDbService>();
var app = builder.Build();
using var scope = app.Services.CreateScope();
var mongoDbService = scope.ServiceProvider.GetRequiredService<MongoDbService>();
var stockCollection = mongoDbService.GetCollection<Stock.Api.Models.Stock>();
if (!stockCollection.FindSync(session => true).Any())
{
    await stockCollection.InsertOneAsync(new Stock.Api.Models.Stock { ProductId = Guid.NewGuid().ToString(), Quantity = 100 });
    await stockCollection.InsertOneAsync(new Stock.Api.Models.Stock { ProductId = Guid.NewGuid().ToString(), Quantity = 200 });
    await stockCollection.InsertOneAsync(new Stock.Api.Models.Stock { ProductId = Guid.NewGuid().ToString(), Quantity = 50 });
}
app.Run();

