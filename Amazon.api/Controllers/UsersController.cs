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
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public UsersController(IUserRepository userRepository, IMapper mapper, IValidationService validationService, IOrderRepository orderRepository)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _validationService = validationService;
            _orderRepository = orderRepository;

        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                var usersDto = _mapper.Map<IEnumerable<UserDto>>(users);
                var response = new ApiResponse<IEnumerable<UserDto>>(usersDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = id };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new
                    {
                        Message = "Error de validación del ID",
                        Errors = validationResult.Errors
                    });
                }
                #endregion

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Usuario no encontrado");

                var userDto = _mapper.Map<UserDto>(user);
                var response = new ApiResponse<UserDto>(userDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
        {
            try
            {
                #region Validaciones
                var validationResult = await _validationService.ValidateAsync(userDto);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación",
                        Errors = validationResult.Errors
                    }));
                }

                // Validar si el email ya existe
                var existingUser = await _userRepository.GetByEmailAsync(userDto.Email);
                if (existingUser != null)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "El email ya está registrado"
                    }));
                }
                #endregion

                var user = _mapper.Map<User>(userDto);
                await _userRepository.AddAsync(user);

                var savedUser = await _userRepository.GetByEmailAsync(user.Email);
                if (savedUser == null)
                    throw new Exception("Error al crear el usuario");

              
                var cart = new Order
                {
                    UserId = savedUser.Id, 
                    Status = "Cart",
                    TotalAmount = 0m,
                    UpdatedAt = DateTime.UtcNow
                };

                await _orderRepository.AddAsync(cart);

                var response = new ApiResponse<User>(savedUser);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error al crear usuario: {ex.Message}"));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto userDto)
        {
            try
            {
                if (id != userDto.Id)
                    return BadRequest("El Id del Usuario no coincide");

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Usuario no encontrado");

                #region Validaciones
                var validationResult = await _validationService.ValidateAsync(userDto);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new { Errors = validationResult.Errors });
                }
                #endregion

                _mapper.Map(userDto, user);
                await _userRepository.UpdateAsync(user);

                var response = new ApiResponse<User>(user);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Usuario no encontrado");

                await _userRepository.DeleteAsync(user);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id}/billetera")]
        public async Task<IActionResult> GetUserBalance(int id)
        {
            try
            {
                #region Validaciones
                var validationRequest = new GetByIdRequest { Id = id };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new
                    {
                        Message = "Error de validación del ID",
                        Errors = validationResult.Errors
                    });
                }
                #endregion

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return NotFound("Usuario no encontrado");

                return Ok(new { UserId = user.Id, Billetera = user.Billetera });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPost("{id}/billetera/llenar/{amount}")]
        public async Task<IActionResult> DebugWallet(int id, decimal amount)
        {
            try
            {

                // 1. Verificar usuario
                var user = await _userRepository.GetByIdAsync(id);

                // 2. Intentar actualizar
                await _userRepository.UpdateWalletAsync(id, amount);

                // 3. Verificar resultado
                var updatedUser = await _userRepository.GetByIdAsync(id);

                return Ok(new
                {
                    Nombre = user.Name,
                    Monto = amount,
                    NewBalance = updatedUser?.Billetera
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
