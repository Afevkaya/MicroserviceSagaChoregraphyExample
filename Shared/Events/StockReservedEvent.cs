using Shared.Messages;

namespace Shared.Events;

public record StockReservedEvent(Guid BuyerId, Guid OrderId, decimal TotalPrice, List<OrderItemMessage> OrderItems);