using Amazon.api.Responses;
using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;
using Amazon.Core.Interface;
using Amazon.infrastructure.DTOs;
using Amazon.Infrastructure.Repositories;
using Amazon.Infrastructure.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Amazon.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public ProductsController(
            IProductRepository productRepository,
            IMapper mapper,
            IValidationService validationService,
            IUserRepository userRepository)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _validationService = validationService;
            _userRepository = userRepository;
        }

        #region DTO con AutoMapper

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
                var response = new ApiResponse<IEnumerable<ProductDto>>(productsDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetbyId(int id)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = id };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound(new ApiResponse<string>("Producto no encontrado"));

                var productDto = _mapper.Map<ProductDto>(product);
                var response = new ApiResponse<ProductDto>(productDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertProduct([FromBody] ProductDto productDto)
        {
            try
            {
                #region Validaciones
                var validationResult = await _validationService.ValidateAsync(productDto);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var seller = await _userRepository.GetByIdAsync(productDto.SellerId);
                if (seller == null)
                {
                    return BadRequest(new ApiResponse<string>("El vendedor especificado no existe"));
                }

                var product = _mapper.Map<Product>(productDto);
                await _productRepository.AddAsync(product);

                var createdProduct = await _productRepository.GetByIdAsync(product.Id);

                var productDtoResponse = _mapper.Map<ProductDto>(createdProduct);

                var response = new ApiResponse<ProductDto>(productDtoResponse);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al crear producto: {ex.Message}"));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto productDto)
        {
            try
            {
                if (id != productDto.Id)
                    return BadRequest(new ApiResponse<string>("El Id del Producto no coincide"));

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound(new ApiResponse<string>("Producto no encontrado"));

                #region Validaciones
                var validationResult = await _validationService.ValidateAsync(productDto);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                _mapper.Map(productDto, product);

                //  GUARDAR CAMBIOS
                await _productRepository.UpdateAsync(product);

                //  OBTENER PRODUCTO ACTUALIZADO
                var updatedProduct = await _productRepository.GetByIdAsync(id);
                var productDtoResponse = _mapper.Map<ProductDto>(updatedProduct);

                var response = new ApiResponse<ProductDto>(productDtoResponse);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al actualizar producto: {ex.Message}"));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductDtoMapper(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound(new ApiResponse<string>("Producto no encontrado"));

                await _productRepository.DeleteAsync(product);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al eliminar producto: {ex.Message}"));
            }
        }

        #endregion


        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            try
            {
                var products = await _productRepository.GetByCategoryAsync(category);
                var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
                var response = new ApiResponse<IEnumerable<ProductDto>>(productsDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpGet("seller/{sellerId}")]
        public async Task<IActionResult> GetProductsBySeller(int sellerId)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = sellerId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID del vendedor",
                        Errors = validationResult.Errors
                    }));
                }
                #endregion

                var products = await _productRepository.GetBySellerAsync(sellerId);
                var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
                var response = new ApiResponse<IEnumerable<ProductDto>>(productsDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpPatch("{id}/stock/{quantity}")]
        public async Task<IActionResult> UpdateStock(int id, int quantity)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = id };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID",
                        Errors = validationResult.Errors
                    }));
                }

                if (quantity <= 0)
                {
                    return BadRequest(new ApiResponse<string>("La cantidad no puede ser negativa o 0"));
                }
                #endregion

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound(new ApiResponse<string>("Producto no encontrado"));

                product.Stock = quantity;
                await _productRepository.UpdateAsync(product);

                var response = new ApiResponse<Product>(product);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }



        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new ApiResponse<string>("Products API funcionando correctamente"));
        }

    }
}