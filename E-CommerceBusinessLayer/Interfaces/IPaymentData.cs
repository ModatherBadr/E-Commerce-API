using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceBusinessLayer.Interfaces
{
    public interface IPaymentData
    {
        Task<PaymentDTO> CreatePaymentAsync(int orderID, int userID, string paymentMethod, CancellationToken cancellationToken = default);

        Task ConfirmPaymentAsync(int paymentID, string result, CancellationToken cancellationToken = default);

    }
}
