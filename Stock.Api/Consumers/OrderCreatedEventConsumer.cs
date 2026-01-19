using MassTransit;
using MongoDB.Driver;
using Shared;
using Shared.Events;
using Stock.Api.Services;

namespace Stock.Api.Consumers;

public class OrderCreatedEventConsumer(
    MongoDbService mongoDbService,
    ISendEndpointProvider sendEndpointProvider,
    IPublishEndpoint publishEndpoint) : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        List<bool> stockResult = [];
        var collection = mongoDbService.GetCollection<Models.Stock>();

        
        foreach (var orderItem in context.Message.OrderItems)
        {
            
            stockResult.Add(await (await collection.FindAsync(s=>s.ProductId == orderItem.ProductId.ToString() && s.Quantity > orderItem.Quantity)).AnyAsync());
        }

        if (!stockResult.TrueForAll(s => s.Equals(true)))
        {
            // Stock işlemi başarısız oldu.
            // Order 'ı uyarıcak event fırlatılacak
            StockNotReservedEvent stockNotReservedEvent = new(context.Message.OrderId, context.Message.BuyerId, "Stock Not Reserved");
            await publishEndpoint.Publish(stockNotReservedEvent);
        }
        else
        {
            // Stock güncellemesi
            foreach (var orderItem in context.Message.OrderItems)
            {
                var stock = await (await collection.FindAsync(s=>s.ProductId == orderItem.ProductId.ToString())).FirstOrDefaultAsync();
                stock.Quantity -= orderItem.Quantity;
                await collection.FindOneAndReplaceAsync(s=>s.ProductId == orderItem.ProductId.ToString(), stock);
            }
            
            StockReservedEvent stockReservedEvent = new(context.Message.BuyerId, context.Message.OrderId, context.Message.TotalPrice, context.Message.OrderItems);
            // Payment uyarılacak
            var sendEndpoint =  await sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMqSettings.Payment_StockReservedEventQueue}"));
            await sendEndpoint.Send(stockReservedEvent);
        }
    }
}