using MassTransit;
using Order.Api.Enums;
using Order.Api.Models.Contexts;
using Shared.Events;

namespace Order.Api.Consumers;

public class PaymentCompletedEventConsumer(OrderApiDbContext dbContext) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var order = await dbContext.Orders.FindAsync(context.Message.OrderId);
        if (order is null)
            throw new NullReferenceException("Order not found");
        order.OrderStatus = OrderStatus.Completed;
        await dbContext.SaveChangesAsync();
    }
}