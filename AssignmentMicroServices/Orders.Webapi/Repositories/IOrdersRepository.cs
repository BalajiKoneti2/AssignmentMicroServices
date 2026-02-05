namespace Orders.Webapi.Repositories
{
    public interface IOrdersRepository
    {
        public Task<List<Data.Orders>> GetAllOrdersAsync();
        public Task<Data.Orders?> GetOrderByIdAsync(int orderId);
        public Task<int> CreateOrderAsync(Data.Orders order);        
    }
}
