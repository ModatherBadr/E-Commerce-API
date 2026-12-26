using E_CommerceBusinessLayer.Exceptions;
using E_CommerceBusinessLayer.Interfaces;

public class PaymentService : IPaymentService
{
    private readonly IPaymentData _paymentData;
    public PaymentService(IPaymentData paymentData)
    {
        _paymentData = paymentData;
    }

    public async Task<PaymentDTO> CreatePaymentAsync(int orderID, int userID, string paymentMethod, CancellationToken cancellationToken = default)
    {
        if (orderID <= 0 || userID <= 0)
            throw new BadRequestException("Invalid ID.");

        return await _paymentData.CreatePaymentAsync(orderID, userID, paymentMethod, cancellationToken);
    }

    public async Task ConfirmPaymentAsync(int paymentID, string result, CancellationToken cancellationToken = default)
    {
        if (paymentID <= 0)
            throw new BadRequestException("Invalid payment ID.");

        if (result != "Succeeded" && result != "Failed")
            throw new BadRequestException("Invalid payment result.");

        await _paymentData.ConfirmPaymentAsync(paymentID, result, cancellationToken);
    }
}