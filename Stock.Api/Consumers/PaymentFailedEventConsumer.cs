using MassTransit;
using MongoDB.Driver;
using Shared.Events;
using Stock.Api.Services;

namespace Stock.Api.Consumers;

public class PaymentFailedEventConsumer(MongoDbService mongoDbService) : IConsumer<PaymentFailedEvent>
{
    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var stocks = mongoDbService.GetCollection<Models.Stock>();
        foreach (var orderItem in context.Message.OrderItems)
        {
            
            var stock = await (await stocks.FindAsync(s=>s.ProductId == orderItem.ProductId.ToString())).FirstOrDefaultAsync();
            if (stock is null)
                throw new NullReferenceException("Stock not found");
            stock.Quantity += orderItem.Quantity;
            await stocks.FindOneAndReplaceAsync(s=>s.ProductId == orderItem.ProductId.ToString(), stock);
        }
    }
}