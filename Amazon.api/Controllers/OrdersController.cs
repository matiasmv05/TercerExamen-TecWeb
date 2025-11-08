using Amazon.api.Responses;
using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;
using Amazon.Core.Interface;
using Amazon.infrastructure.DTOs;
using Amazon.Infrastructure.DTOs;
using Amazon.Infrastructure.Repositories;
using Amazon.Infrastructure.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public OrdersController(
            IOrderService orderService,
            IMapper mapper,
            IValidationService validationService

            )
        {
            _orderService = orderService;
            _mapper = mapper;
            _validationService = validationService;
        }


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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderId(int id)
        {
            try
            {
                var orders = await _orderService.GetByIdOrderAsync(id);
                var orderDto = _mapper.Map<OrderDto>(orders);
                var response = new ApiResponse<OrderDto>(orderDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSimpleOrder([FromBody] CrearOrdenRequest CrearOrden)
        {
            try {
                var validationResult = await _validationService.ValidateAsync(CrearOrden);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new { Errors = validationResult.Errors });
                }
                var order = _mapper.Map<Order>(CrearOrden);
                await _orderService.CreatedOrder(order);

                var Orden = await _orderService.GetByIdOrderAsync(order.Id);
                var OrdenRequest = _mapper.Map<OrderDto>(Orden);
                var response = new ApiResponse<OrderDto>(OrdenRequest);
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
                await _orderService.DeleteAsync(order);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al eliminar orden: {ex.Message}"));
            }
        }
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
                    return BadRequest(new { Errors = validationResult.Errors });
                }
                #endregion

                var cart = await _orderService.GetUserCartAsync(userId);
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

        [HttpPost("Product/{productId}/Order/{orderId}/quantity/{quantity}/cart")]
        public async Task<IActionResult> IntroduceItemCart(int productId, int orderId, int quantity)
        {
            try
            {
                var order = await _orderService.GetByIdOrderAsync(orderId);

                var product = await _orderService.GetByIdProductAsync(productId);

                var OrderItem = await _orderService.GetUserCartAsync(order.UserId);
                var newItem = new Order_Item
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    OrderId = order.Id
                };

                await _orderService.InsertProductIntoCart(newItem);
                var newItemDto = _mapper.Map<OrderItemDto>(newItem);
                var response = new ApiResponse<OrderItemDto>(newItemDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);

            }
        }

        [HttpDelete("user/{userId}/products/{productId}")]
        public async Task<IActionResult> EliminarItemCarrito(int userId, int productId)
        {

            var user = await _orderService.GetByIdUserAsync(userId);

            var product = await _orderService.GetByIdProductAsync(productId);

            var Carrito = await _orderService.GetUserCartAsync(userId);

            var item = await _orderService.GetOrderItemAsync(Carrito.Id, productId);
            await _orderService.DeleteItemAsync(item);
            return NoContent();


        }


        [HttpPost("user/{userId}/process-payment")]
        public async Task<IActionResult> ProcessPaymentAsync(int userId)
        {
            try
            {
                var payment = await _orderService.ProcessPaymentAsync(userId);
                var paymentDto = _mapper.Map<PaymentDto>(payment);
                var response = new ApiResponse<PaymentDto>(paymentDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }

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