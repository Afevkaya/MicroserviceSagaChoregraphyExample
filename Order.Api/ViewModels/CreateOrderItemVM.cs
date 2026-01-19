namespace Order.Api.ViewModels;

public record CreateOrderItemVM(string ProductId,int Quantity,decimal UnitPrice);