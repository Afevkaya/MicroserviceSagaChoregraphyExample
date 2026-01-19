using MassTransit;
using Payment.Api.Consumers;
using Shared;
using Shared.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<StockReservedEventConsumer>();
    configurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq"]);
        cfg.ReceiveEndpoint(RabbitMqSettings.Payment_StockReservedEventQueue,
            e => e.ConfigureConsumer<StockReservedEventConsumer>(context));
    });
});
var app = builder.Build();

app.Run();
