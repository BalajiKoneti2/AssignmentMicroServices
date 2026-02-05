namespace Orders.Webapi.Models
{
    public class CreateOrderRequestModel
    {
        public string? CustomerName { get; set; }
        public List<OrderItemRequestModel>? Items { get; set; }
    }
}
