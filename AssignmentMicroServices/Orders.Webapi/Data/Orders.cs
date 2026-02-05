namespace Orders.Webapi.Data
{
    public class Orders
    {
        public int OrderId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string? Status { get; set; }
        public List<OrderItems> OrderItems { get; set; } = new();
    }
}
