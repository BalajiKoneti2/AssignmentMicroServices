using Orders.Webapi.Models;

namespace Orders.Webapi.Services
{
    public class OrderService : IOrderService
    {
        private readonly Repositories.IOrdersRepository _ordersRepository;
        private readonly IProductServiceClient _productServiceClient;

        public OrderService(Repositories.IOrdersRepository ordersRepository, IProductServiceClient productServiceClient)
        {
            _ordersRepository = ordersRepository;
            _productServiceClient = productServiceClient;
        }

        public async Task<int> CreateOrderAsync(CreateOrderRequestModel orderModel)
        {
            foreach (var item in orderModel.Items!)
            {
                var productExists = await _productServiceClient.CheckAvailabilityAsync(item.ProductId);

                if (!productExists.IsAvailable || productExists.AvailableStock < item.Quantity)
                {
                    return -1; 
                }
            }
            var orders = new Data.Orders
            {
                CustomerName = orderModel.CustomerName!,
                OrderDate = DateTime.UtcNow,
                Status = "Created",
                OrderItems = orderModel.Items!.Select(i => new Data.OrderItems
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };
            return await _ordersRepository.CreateOrderAsync(orders);
        }

        public async Task<List<OrdersModel>> GetAllOrdersAsync()
        {
            var ordersData = await _ordersRepository.GetAllOrdersAsync();
            var ordersModelList = ordersData.Select(o => new OrdersModel
            {
                OrderId = o.OrderId,
                CustomerName = o.CustomerName,
                OrderDate = o.OrderDate,
                Status = o.Status
            }).ToList();
            return ordersModelList;
        }

        public async Task<OrdersModel?> GetOrderByIdAsync(int orderId)
        {
            var orderData = await _ordersRepository.GetOrderByIdAsync(orderId);
            if (orderData == null)
            {
                return null;
            }
            return new OrdersModel
            {
                OrderId = orderData.OrderId,
                CustomerName = orderData.CustomerName,
                OrderDate = orderData.OrderDate,
                Status = orderData.Status
            };
        }
    }
}
