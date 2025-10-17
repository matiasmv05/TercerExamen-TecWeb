using Amazon.api.Responses;
using Amazon.Core.CustomEntities;
using Amazon.Core.Entities;
using Amazon.Core.Interface;
using Amazon.Infrastructure.DTOs;
using Amazon.Infrastructure.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace Amazon.api.Controllers
    {
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;

        public PaymentsController(
            IPaymentRepository paymentRepository,
            IMapper mapper,
            IValidationService validationService)
        {
            _paymentRepository = paymentRepository;
            _mapper = mapper;
            _validationService = validationService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            try
            {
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

                var payment = await _paymentRepository.GetByIdAsync(id);
                if (payment == null)
                    return NotFound(new ApiResponse<string>("Pago no encontrado"));

                var paymentDto = _mapper.Map<PaymentDto>(payment);
                return Ok(new ApiResponse<PaymentDto>(paymentDto));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetPaymentByOrderId(int orderId)
        {
            try
            {
                var validationRequest = new GetByIdRequest { Id = orderId };
                var validationResult = await _validationService.ValidateAsync(validationRequest);

                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<object>(new
                    {
                        Message = "Error de validación del ID de orden",
                        Errors = validationResult.Errors
                    }));
                }

                var payment = await _paymentRepository.GetByOrderIdAsync(orderId);
                if (payment == null)
                    return NotFound(new ApiResponse<string>("No se encontró pago para esta orden"));

                var paymentDto = _mapper.Map<PaymentDto>(payment);
                return Ok(new ApiResponse<PaymentDto>(paymentDto));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            try
            {
                var payments = await _paymentRepository.GetAllAsync();
                var paymentsDto = _mapper.Map<IEnumerable<PaymentDto>>(payments);
                return Ok(new ApiResponse<IEnumerable<PaymentDto>>(paymentsDto));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new ApiResponse<string>($"Error: {ex.Message}"));
            }
        }
        
    }
  }
