using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;
using Amazon.Core.Exceptions;
using System.Net;
using Amazon.Core.Interface;

namespace Amazon.Core.Services
{
    public class OrderService : IOrderService
    {
        //private readonly IOrderRepository _orderRepository;
        //private readonly IUserRepository _userRepository;
        //private readonly IProductRepository _productRepository;
        //private readonly IPaymentRepository _paymentRepository;

        public readonly IUnitOfWork _unitOfWork;


        public OrderService(
            //IOrderRepository orderRepository,
            //IUserRepository userRepository,
            //IProductRepository productRepository,
            //IPaymentRepository paymentRepository)
             IUnitOfWork unitOfWork)
            {
            //_orderRepository = orderRepository;
            //_userRepository = userRepository;
            //_productRepository = productRepository;
            //_paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
        }

       
        /// //////////////////////////////////////////////////////////////////

        public async Task<IEnumerable<Order>> GetAllOrderAsync()
        {
            return await _unitOfWork.OrderRepository.GetAll();
        }

        /// //////////////////////////////////////////////////////////////////


        public async Task<Order> GetByIdOrderAsync(int id)
        {
            return await _unitOfWork.OrderRepository.GetByIdAsync(id);
        }

        /// //////////////////////////////////////////////////////////////////

        public async Task<Order> GetUserCartAsync(int userId)
        {
            return await _unitOfWork.OrderRepository.GetUserCartAsync(userId);
        }

        public async Task InsertAsync(Order order)
        {

                await _unitOfWork.OrderRepository.Add(order);
                await _unitOfWork.SaveChangesAsync();


        }

        public async Task UpdateAsync(Order order)  
        {
            await _unitOfWork.OrderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteAsync(Order order)  
        {
            await _unitOfWork.OrderRepository.Delete(order.Id);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task<User> GetByIdUserAsync(int id)
        {
            return await _unitOfWork.UserRepository.GetById(id);
        }

        public async Task<Product> GetByIdProductAsync(int id)
        {
            return await _unitOfWork.ProductRepository.GetById(id);
        }

        public async Task UpdateUserAsync(User user)
        {
            await _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task UpdateProductAsync(Product product)
        {
            await _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task AddPayment(Payment payment)
        {
            await _unitOfWork.PaymentRepository.Add(payment);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task CreatedOrder(Order order)
        {
            var user= await GetByIdUserAsync(order.UserId);
            order.User = user;
            foreach (var item in order.OrderItems)
            {
                var product = await GetByIdProductAsync(item.ProductId);
                item.UnitPrice = product.Price;
            }
            await InsertAsync(order);
        }

        public async Task InsertProductIntoCart(Order_Item orderItem)
        {
            await _unitOfWork.OrderItemRepository.AddProductIntoCart(orderItem);
        }

        public async Task UpdateUser(User user)
        {
            await _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteItemAsync(Order_Item order)
        {
            await _unitOfWork.OrderItemRepository.DeleteItemAsync(order);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task<Order_Item> GetOrderItemAsync(int orderId, int productId)
        {
            return await _unitOfWork.OrderItemRepository.GetOrderItemAsync(orderId, productId);
        }

        public async Task<Payment> ProcessPaymentAsync(int userId)
        {

                // 1. Obtener el carrito del usuario
                var cart = await GetUserCartAsync(userId);

                // 2. Obtener usuario y calcular total
                var user = await GetByIdUserAsync(userId);
                var totalAmount = cart.OrderItems.Sum(item => item.Subtotal);

                // 5. Validar stock
                foreach (var item in cart.OrderItems)
                {
                    var product = await GetByIdProductAsync(item.ProductId);
                    if (product.Stock < item.Quantity)
                        throw new Exception($"Stock insuficiente para {product.Name}. Disponible: {product.Stock}, Solicitado: {item.Quantity}");
                }

                // 6. Crear el pago
                var payment = new Payment
                {
                    OrderId = cart.Id,
                    Status = "Completed",
                    TotalAmount = totalAmount,
                    CreatedAt = DateTime.UtcNow,
                    Order = cart
                };
                await AddPayment(payment);

                // 7. Descontar del saldo
                user.Billetera -= totalAmount;
                await UpdateUserAsync(user);

                // 8. Actualizar stock
                foreach (var item in cart.OrderItems)
                {
                    var product = await GetByIdProductAsync(item.ProductId);
                    product.Stock -= item.Quantity;
                    await UpdateProductAsync(product);
                }

                // 9. Cambiar estado de la orden a "Paid"
                cart.Status = "Paid";
                cart.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(cart);

                return payment;

        }
    }
}
