using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

public class PaymentData : IPaymentData
{
    private readonly SqlConnectionFactory _connectionFactory;

    public PaymentData(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<PaymentDTO> CreatePaymentAsync(int orderID, int userID, string paymentMethod, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_CreatePayment", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
        command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 30).Value = paymentMethod;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return new PaymentDTO
            {
                PaymentID = reader.GetInt32(reader.GetOrdinal("PaymentID")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
            };
        }

        throw new InvalidOperationException("Payment result was not returned.");
    }

    public async Task ConfirmPaymentAsync(int paymentID, string result, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_ConfirmPayment", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;

        command.Parameters.Add("@Result", SqlDbType.NVarChar, 30).Value = result;

        await connection.OpenAsync(cancellationToken);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

