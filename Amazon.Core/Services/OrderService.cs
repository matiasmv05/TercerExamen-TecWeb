using Amazon.Core.Entities;
using Amazon.Core.Interface;
using Amazon.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Amazon.Core.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPaymentRepository _paymentRepository;


        public OrderService(
            IOrderRepository orderRepository,
            IUserRepository userRepository,
            IProductRepository productRepository,
            IPaymentRepository paymentRepository)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _paymentRepository = paymentRepository;

        }

       
        /// //////////////////////////////////////////////////////////////////

        public async Task<IEnumerable<Order>> GetAllOrderAsync()
        {
            return await _orderRepository.GetAllAsync();
        }

        /// //////////////////////////////////////////////////////////////////


        public async Task<Order> GetByIdOrderAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);
        }

        /// //////////////////////////////////////////////////////////////////

        public async Task<Order> GetUserCartAsync(int userId)
        {
            return await _orderRepository.GetUserCartAsync(userId);
        }

        public async Task InsertAsync(Order order)
        {
            await _orderRepository.AddAsync(order);
        }

        public async Task UpdateAsync(Order order)  
        {
            await _orderRepository.UpdateAsync(order);  
        }

        public async Task DeleteAsync(Order order)  
        {
            await _orderRepository.DeleteAsync(order);  
        }

        public async Task AddToCartAsync(int userId, int productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");

            var cart = await _orderRepository.GetUserCartAsync(userId);
            if (cart == null)
            {
                cart = new Order { UserId = userId, Status = "Cart" };
                await _orderRepository.AddAsync(cart);
                // Recargar el carrito para obtener el ID generado
                cart = await _orderRepository.GetUserCartAsync(userId);
            }

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                throw new Exception("Producto no encontrado");

            if (product.Stock < quantity)
                throw new Exception($"Stock insuficiente. Disponible: {product.Stock}");

            var existingItem = await _orderRepository.GetOrderItemAsync(cart.Id, productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.OrderItems.Add(new Order_Item
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price
                });
            }

            await _orderRepository.UpdateAsync(cart);
        }

        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await _orderRepository.GetUserCartAsync(userId);
            if (cart != null)
            {
                var item = await _orderRepository.GetOrderItemAsync(cart.Id, productId);
                if (item != null)
                {
                    cart.OrderItems.Remove(item);
                    await _orderRepository.UpdateAsync(cart); 
                }
            }
        }

        public async Task<Order> CheckoutAsync(int userId)
        {
            var cart = await _orderRepository.GetUserCartAsync(userId);
            if (cart == null || !cart.OrderItems.Any())
                throw new Exception("Carrito vacío");

            cart.Status = "Pending";
            cart.TotalAmount = cart.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);

            await _orderRepository.UpdateAsync(cart); 
            return cart;
        }

        public async Task<Payment> ProcessPaymentAsync(int userId)
        {
            // 1. Obtener el carrito del usuario
            var cart = await _orderRepository.GetUserCartAsync(userId);
            if (cart == null || !cart.OrderItems.Any())
                throw new Exception("El carrito está vacío");

            // 2. Obtener usuario y calcular total
            var user = await _userRepository.GetByIdAsync(userId);
            var totalAmount = cart.OrderItems.Sum(item => item.Quantity * item.UnitPrice);

            // 3. Validar saldo
            if (user.Billetera < totalAmount)
                throw new Exception($"Saldo insuficiente" );

            // 4. Validar stock
            foreach (var item in cart.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product.Stock < item.Quantity)
                    throw new Exception($"Stock insuficiente para {product.Name}. Disponible: {product.Stock}, Solicitado: {item.Quantity}");
            }

            // 5. Crear el pago
            var payment = new Payment
            {
                OrderId = cart.Id,
                TotalAmount = totalAmount,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            };
            await _paymentRepository.AddAsync(payment);

            // 6. Descontar del saldo
            user.Billetera -= totalAmount;
            await _userRepository.UpdateAsync(user);

            // 7. Actualizar stock
            foreach (var item in cart.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                product.Stock -= item.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            // 8. Cambiar estado
            cart.Status = "Paid";
            cart.UpdatedAt = DateTime.UtcNow;
            await _orderRepository.UpdateAsync(cart);

            // 9. Crear nuevo carrito vacío
            var newCart = new Order
            {
                UserId = userId,
                Status = "Cart",
                UpdatedAt = DateTime.UtcNow
            };
            await _orderRepository.AddAsync(newCart);

            return payment;
        }

    }
}
