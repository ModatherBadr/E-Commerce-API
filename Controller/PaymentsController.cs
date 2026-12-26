using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_CommerceApiProject.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public class CreatePaymentRequest
        {
            public string PaymentMethod { get; set; } = string.Empty;
        }


        [HttpPost("orders/{id:int}")]
        public async Task<IActionResult> CreatePayment(int id, [FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
        {
            string? value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(value, out int userID) || userID <= 0)
                throw new UnauthorizedException("Invalid user identity.");

            PaymentDTO payment = await _paymentService.CreatePaymentAsync(id, userID, request.PaymentMethod, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, payment);
        }

        [HttpPatch("{id:int}/confirm")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ConfirmPayment(int id, [FromBody] ConfirmPaymentRequest request,CancellationToken cancellationToken)
        {
            await _paymentService.ConfirmPaymentAsync(id, request.Result, cancellationToken);

            return NoContent();
        }
    }
}
