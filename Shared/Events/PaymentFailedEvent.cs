using Shared.Messages;

namespace Shared.Events;

public record PaymentFailedEvent(Guid OrderId, string Message, List<OrderItemMessage> OrderItems);