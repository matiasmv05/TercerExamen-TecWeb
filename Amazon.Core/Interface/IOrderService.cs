using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;

namespace Amazon.Core.Interface 
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrderAsync();
        Task<Order> GetByIdOrderAsync(int id);
        Task<Product> GetByIdProductAsync(int id);
        Task<User> GetByIdUserAsync(int id);
        Task<Order> GetUserCartAsync(int userId);
        Task InsertProductIntoCart(Order_Item orderItem);
        Task DeleteItemAsync(Order_Item orderItem);
        Task<Order_Item> GetOrderItemAsync(int orderId, int productId);
        Task InsertAsync(Order order);
        Task UpdateAsync(Order order);
        Task UpdateUserAsync(User user);
        Task UpdateProductAsync(Product product);
        Task DeleteAsync(Order order);
        Task AddPayment(Payment payment);
        Task CreatedOrder(Order order);
        Task<Payment> ProcessPaymentAsync(int userId);
    }
}