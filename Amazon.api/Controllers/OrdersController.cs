using Amazon.api.Responses;
using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;
using Amazon.Core.Interface;
using Amazon.Core.Interfaces;
using Amazon.infrastructure.DTOs;
using Amazon.Infrastructure.DTOs;
using Amazon.Infrastructure.Repositories;
using Amazon.Infrastructure.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Amazon.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;

        public OrdersController(
            IOrderService orderService,
            IMapper mapper,
            IValidationService validationService,
            IUserRepository userRepository,
            IProductRepository productRepository,
            IOrderRepository orderRepository,
            IPaymentRepository paymentRepository
            )
        {
            _orderService = orderService;
            _mapper = mapper;
            _validationService = validationService;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
        }

        #region Endpoints Básicos de Ordenes
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrderAsync();
                var ordersDto = _mapper.Map<IEnumerable<OrderDto>>(orders);
                var response = new ApiResponse<IEnumerable<OrderDto>>(ordersDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpPost("user/{userId}/product/{productId}/quantity/{quantity}")]
        public async Task<IActionResult> CreateSimpleOrder(int userId, int productId, int quantity)
        {
            try
            {
                #region Validaciones básicas
                if (quantity <= 0)
                {
                    return BadRequest(new ApiResponse<string>("La cantidad debe ser mayor a 0"));
                }

                var userValidation = new GetByIdRequest { Id = userId };
                var userValidationResult = await _validationService.ValidateAsync(userValidation);

                if (!userValidationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = userValidationResult.Errors
                    }));
                }

                var productValidation = new GetByIdRequest { Id = productId };
                var productValidationResult = await _validationService.ValidateAsync(productValidation);

                if (!productValidationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de producto",
                        Errors = productValidationResult.Errors
                    }));
                }
                #endregion

                // 1. Validar que el usuario existe
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                    return NotFound(new ApiResponse<string>("Usuario no encontrado"));

                // 2. Validar que el producto existe
                var product = await _productRepository.GetByIdAsync(productId);
                if (product == null)
                    return NotFound(new ApiResponse<string>("Producto no encontrado"));

                // 3. Validar stock disponible
                if (product.Stock < quantity)
                {
                    return BadRequest(new ApiResponse<string>(
                        $"Stock insuficiente para {product.Name}. Disponible: {product.Stock}, Solicitado: {quantity}"));
                }

                // 4. Crear la orden
                var order = new Order
                {
                    UserId = userId,
                    User = user,
                    Status = "Pending",
                    UpdatedAt = DateTime.UtcNow,
                    OrderItems = new List<Order_Item>
                    {
                        new Order_Item
                        {
                            ProductId = productId,
                            Product = product,
                            Quantity = quantity,
                            UnitPrice = product.Price
                        }
                    },
                    TotalAmount = quantity * product.Price
                };

                // 5. Guardar la orden
                await _orderService.InsertAsync(order);

                // 6. Preparar respuesta
                var responseData = new
                {
                    OrderId = order.Id,
                    UserId = order.UserId,
                    UserName = user.Name,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    CreatedAt = order.UpdatedAt,
                    OrderItem = new
                    {
                        ProductId = productId,
                        ProductName = product.Name,
                        Quantity = quantity,
                        UnitPrice = product.Price,
                        Subtotal = order.TotalAmount
                    },
                    Message = "Orden creada exitosamente"
                };

                var response = new ApiResponse<object>(responseData);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al crear orden: {ex.Message}"));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderDtoMapper(int id)
        {
            try
            {
                var order = await _orderService.GetByIdOrderAsync(id);
                if (order == null)
                    return NotFound(new ApiResponse<string>("Orden no encontrada"));

                await _orderService.DeleteAsync(order);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al eliminar orden: {ex.Message}"));
            }
        }
        #endregion

        #region Gestión de Carrito con Mapper

        [HttpGet("user/{userId}/cart")]
        public async Task<IActionResult> GetUserCartDtoMapper(int userId)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = userId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var cart = await _orderService.GetUserCartAsync(userId);
                if (cart == null)
                    return NotFound(new ApiResponse<string>("Carrito no encontrado"));

                var cartDto = _mapper.Map<OrderDto>(cart);
                var response = new ApiResponse<OrderDto>(cartDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpPost("{userId}/products/{productId}/quantity/{quantity}")]
        public async Task<IActionResult> AddToCartDtoMapper(int userId, int productId, int quantity)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = userId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = validationResult.Errors
                    }));
                }

                if (quantity <= 0)
                {
                    return BadRequest(new ApiResponse<string>("La cantidad debe ser mayor a 0"));
                }
                #endregion

                await _orderService.AddToCartAsync(userId, productId, quantity);

                return Ok(new ApiResponse<string>("Producto agregado al carrito exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<string>(ex.Message));
            }
        }

        [HttpDelete("user/{userId}/products/{productId}")]
        public async Task<IActionResult> RemoveFromCartDtoMapper(int userId, int productId)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = userId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                await _orderService.RemoveFromCartAsync(userId, productId);

                return Ok(new ApiResponse<string>("Producto removido del carrito exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<string>(ex.Message));
            }
        }

        #endregion

        #region Proceso de Compra con Mapper

        [HttpPost("{userId}/checkout")]
        public async Task<IActionResult> CheckoutDtoMapper(int userId)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = userId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var order = await _orderService.CheckoutAsync(userId);
                var orderDto = _mapper.Map<OrderDto>(order);

                return Ok(new ApiResponse<object>(new
                {
                    Order = orderDto,
                    Message = "Checkout realizado exitosamente"
                }));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<string>(ex.Message));
            }
        }

        [HttpPost("user/{userId}/process-payment")]
        public async Task<Payment> ProcessPaymentAsync(int userId)
        {
            // 1. Obtener el carrito del usuario
            var cart = await _orderRepository.GetUserCartAsync(userId);
            if (cart == null || !cart.OrderItems.Any())
                throw new Exception("El carrito está vacío");

            // 2. Obtener usuario y calcular total
            var user = await _userRepository.GetByIdAsync(userId);
            var totalAmount = cart.OrderItems.Sum(item => item.Quantity * item.UnitPrice);

            // 3. DEBUG: Mostrar información detallada
            var debugInfo = new
            {
                UserBalance = user.Billetera,
                CalculatedTotal = totalAmount,
                Difference = user.Billetera - totalAmount,
                Items = cart.OrderItems.Select(item => new
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Quantity * item.UnitPrice
                }).ToList()
            };

            // 4. Validar saldo con información de debug
            if (user.Billetera < totalAmount )
            {
                throw new Exception($"Saldo insuficiente. Disponible: {user.Billetera}, Total: {totalAmount}");
            }
            // El resto del código se mantiene igual...
            // 5. Validar stock
            foreach (var item in cart.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product.Stock < item.Quantity)
                    throw new Exception($"Stock insuficiente para {product.Name}. Disponible: {product.Stock}, Solicitado: {item.Quantity}");
            }

            // 6. Crear el pago
            var payment = new Payment
            {
                OrderId = cart.Id,
                TotalAmount = totalAmount,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            };
            await _paymentRepository.AddAsync(payment);

            // 7. Descontar del saldo
            user.Billetera -= totalAmount;
            await _userRepository.UpdateAsync(user);

            // 8. Actualizar stock
            foreach (var item in cart.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                product.Stock -= item.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            // 9. Cambiar estado de la orden a "Paid"
            cart.Status = "Paid";
            cart.UpdatedAt = DateTime.UtcNow;
            await _orderRepository.UpdateAsync(cart);

            // 10. Crear nuevo carrito vacío
            var newCart = new Order
            {
                UserId = userId,
                Status = "Cart",
                UpdatedAt = DateTime.UtcNow
            };
            await _orderRepository.AddAsync(newCart);

            return payment;
        }

        [HttpGet("user/{userId}/orders")]
        public async Task<IActionResult> GetUserOrders(int userId)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = userId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de usuario",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var orders = await _orderService.GetAllOrderAsync();
                var ordersDto = _mapper.Map<IEnumerable<OrderDto>>(orders);

                var response = new ApiResponse<IEnumerable<OrderDto>>(ordersDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }
        #endregion
    }
}