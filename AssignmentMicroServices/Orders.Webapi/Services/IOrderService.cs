using Orders.Webapi.Models;

namespace Orders.Webapi.Services
{
    public interface IOrderService
    {
        public Task<List<Models.OrdersModel>> GetAllOrdersAsync();
        public Task<Models.OrdersModel?> GetOrderByIdAsync(int orderId);
        public Task<int> CreateOrderAsync(CreateOrderRequestModel orderModel);       
    }
}
