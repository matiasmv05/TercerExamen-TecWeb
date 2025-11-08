using Amazon.Core.Entities;
using Amazon.Core.Interface;

public interface IOrderRepository : IBaseRepository<Order>
{
    Task<Order> GetByIdAsync(int id);
    //Task<IEnumerable<Order>> GetAllAsync(int limit = 10);
    Task<Order> GetUserCartAsync(int userId);
    ////Task<Order_Item> GetOrderItemAsync(int orderId, int productId);
    //Task AddAsync(Order order);
    //Task UpdateAsync(Order order);
    //Task DeleteAsync(Order order);
    ////Task AddProductIntoCart(Order_Item orderItem);
    ////Task DeleteItemAsync(Order_Item order);
}
