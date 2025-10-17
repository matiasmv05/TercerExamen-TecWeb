using Amazon.Core.Entities;

namespace Amazon.Core.Interfaces 
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrderAsync();
        Task<Order> GetByIdOrderAsync(int id);
        Task<Order> GetUserCartAsync(int userId);
        Task AddToCartAsync(int userId, int productId, int quantity);
        Task RemoveFromCartAsync(int userId, int productId);
        Task<Order> CheckoutAsync(int userId);
        Task InsertAsync(Order order);
        Task UpdateAsync(Order order); 
        Task DeleteAsync(Order order);
        Task<Payment> ProcessPaymentAsync(int userId);

    }
}