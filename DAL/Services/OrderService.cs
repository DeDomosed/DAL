using DAL.DataContexts;
using DAL.Models;

namespace DAL.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context = new();

        public async Task<Order> CreateOrderAsync(Order order)
        {
            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return order;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании заказа: {ex.InnerException.Message}");
            }
        }
    }
}
