using Amazon.Core.Entities;

public interface IOrderRepository
{
    Task<Order> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order> GetUserCartAsync(int userId);
    Task<Order_Item> GetOrderItemAsync(int orderId, int productId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task DeleteAsync(Order order);
}
