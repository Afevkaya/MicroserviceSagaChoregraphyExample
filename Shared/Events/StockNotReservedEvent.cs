namespace Shared.Events;

public record StockNotReservedEvent(Guid OrderId, Guid BuyerId, string Message);