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
                var payment = await _paymentRepository.GetByIdAsync(id);
                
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
                var payment = await _paymentRepository.GetByOrderIdAsync(orderId);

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
