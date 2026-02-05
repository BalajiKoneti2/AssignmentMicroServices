
using Microsoft.EntityFrameworkCore;

namespace Orders.Webapi.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly Data.OrdersDbContext _context;
        public OrdersRepository(Data.OrdersDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateOrderAsync(Data.Orders order)
        {
            await _context.Orders.AddAsync(order);
            return await _context.SaveChangesAsync();
        }      

        public async Task<List<Data.Orders>> GetAllOrdersAsync()
        {
            return await _context.Orders.Include(o => o.OrderItems).ToListAsync();
        }

        public async Task<Data.Orders?> GetOrderByIdAsync(int orderId)
        {
           return await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == orderId);
        }        
    }
}
