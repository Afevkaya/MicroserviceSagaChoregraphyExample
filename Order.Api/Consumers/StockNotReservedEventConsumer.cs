using MassTransit;
using Order.Api.Models.Contexts;
using Shared.Events;

namespace Order.Api.Consumers;

public class StockNotReservedEventConsumer(OrderApiDbContext dbContext) : IConsumer<StockNotReservedEvent>
{
    public async Task Consume(ConsumeContext<StockNotReservedEvent> context)
    {
        var order = await dbContext.Orders.FindAsync(context.Message.OrderId);
        if (order is null)
            throw new NullReferenceException("Order not found");
        order.OrderStatus = Enums.OrderStatus.Failed;
        await dbContext.SaveChangesAsync();
    }
}