using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IPaymentService
{
    Task<PaymentDTO> CreatePaymentAsync(int orderID, int userID, string paymentMethod, CancellationToken cancellationToken = default);
    Task ConfirmPaymentAsync(int paymentID, string result, CancellationToken cancellationToken = default);
}


