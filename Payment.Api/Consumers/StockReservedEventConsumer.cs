using MassTransit;
using Shared.Events;

namespace Payment.Api.Consumers;

public class StockReservedEventConsumer(IPublishEndpoint publishEndpoint) : IConsumer<StockReservedEvent>
{
    public async Task Consume(ConsumeContext<StockReservedEvent> context)
    {
        if (!true)
        {
            // Ödeme başarılı
            PaymentCompletedEvent paymentCompletedEvent = new(context.Message.OrderId);
            await publishEndpoint.Publish(paymentCompletedEvent);
        }
        else
        {
            // Ödeme başarısız
            PaymentFailedEvent paymentFailedEvent =
                new(context.Message.OrderId, "Payment failed", context.Message.OrderItems);
            await publishEndpoint.Publish(paymentFailedEvent);
        }
    }
}