using MassTransit;
using Microsoft.EntityFrameworkCore;
using Order.Api.Consumers;
using Order.Api.Enums;
using Order.Api.Models;
using Order.Api.Models.Contexts;
using Order.Api.ViewModels;
using Shared;
using Shared.Events;
using Shared.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<PaymentCompletedEventConsumer>();
    configurator.AddConsumer<PaymentFailedEventConsumer>();
    configurator.AddConsumer<StockNotReservedEventConsumer>();
    configurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq"]);
        cfg.ReceiveEndpoint(RabbitMqSettings.Order_PaymentCompletedEventQueue, e => e.ConfigureConsumer<PaymentCompletedEventConsumer>(context));
        cfg.ReceiveEndpoint(RabbitMqSettings.Order_PaymentFailedEventQueue, e => e.ConfigureConsumer<PaymentFailedEventConsumer>(context));
        cfg.ReceiveEndpoint(RabbitMqSettings.Order_StockNotReservedEventQueue, e => e.ConfigureConsumer<StockNotReservedEventConsumer>(context));
    });
});

builder.Services.AddDbContext<OrderApiDbContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

var app = builder.Build();

app.MapPost("/create-order", async (CreateOrderVM model, OrderApiDbContext dbContext, IPublishEndpoint publishEndpoint) =>
{
    Order.Api.Models.Order order = new()
    {
        BuyerId = Guid.TryParse(model.BuyerId, out var buyerId) ? buyerId : Guid.NewGuid(),
        OrderItems = model.OrderItems.Select(oi => new OrderItem()
        {
            Quantity = oi.Quantity,
            UnitPrice = oi.UnitPrice,
            ProductId = Guid.Parse(oi.ProductId),
        }).ToList(),
        OrderStatus = OrderStatus.Suspend,
        CreatedDate = DateTime.UtcNow,
        TotalPrice = model.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice)
    };
    await dbContext.Orders.AddAsync(order);
    await dbContext.SaveChangesAsync();

    OrderCreatedEvent orderCreatedEvent = new(order.Id, order.BuyerId, order.TotalPrice,
        order.OrderItems.Select(oi => new OrderItemMessage(oi.ProductId, oi.Quantity, oi.UnitPrice)).ToList());
    await publishEndpoint.Publish(orderCreatedEvent);
});

app.Run();


