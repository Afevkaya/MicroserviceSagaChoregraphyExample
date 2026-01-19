namespace Order.Api.ViewModels;

public record CreateOrderVM(string BuyerId,List<CreateOrderItemVM> OrderItems);