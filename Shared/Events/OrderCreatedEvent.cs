using Shared.Messages;

namespace Shared.Events;

public record OrderCreatedEvent(Guid OrderId, Guid BuyerId, decimal TotalPrice, List<OrderItemMessage> OrderItems);