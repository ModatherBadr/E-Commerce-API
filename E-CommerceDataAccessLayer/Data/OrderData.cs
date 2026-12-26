using E_CommerceDataAccessLayer;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

public class OrderData : IOrderData
{
    private readonly SqlConnectionFactory _connectionFactory;

    public OrderData(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateOrderAsync(int userID, int addressID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_CreateOrder", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
        command.Parameters.Add("@AddressID", SqlDbType.Int).Value = addressID;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException("Failed to create order.");

        return Convert.ToInt32(result);
    }

    public async Task<OrderDTO?> GetOrderByIDAsync(int orderID, int? userID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetOrderByID", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = (object?)userID ?? DBNull.Value;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return new OrderDTO
            {
                OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                AddressID = reader.GetInt32(reader.GetOrdinal("AddressID")),
                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
                ShippingPhone = reader.GetString(reader.GetOrdinal("ShippingPhone")),
                ShippingCountry = reader.GetString(reader.GetOrdinal("ShippingCountry")),
                ShippingCity = reader.GetString(reader.GetOrdinal("ShippingCity")),
                ShippingState = reader.IsDBNull(reader.GetOrdinal("ShippingState")) ? null : reader.GetString(reader.GetOrdinal("ShippingState")),
                ShippingStreet = reader.GetString(reader.GetOrdinal("ShippingStreet")),
                ShippingPostalCode = reader.IsDBNull(reader.GetOrdinal("ShippingPostalCode")) ? null : reader.GetString(reader.GetOrdinal("ShippingPostalCode"))
            };
        }

        return null;
    }

    public async Task<List<OrderDTO>> GetOrdersByUserAsync(int userID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetOrdersByUser", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<OrderDTO> orders = new();

        while (await reader.ReadAsync(cancellationToken))
        {
            orders.Add(new OrderDTO
            {
                OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                AddressID = reader.GetInt32(reader.GetOrdinal("AddressID")),
                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
                ShippingPhone = reader.GetString(reader.GetOrdinal("ShippingPhone")),
                ShippingCountry = reader.GetString(reader.GetOrdinal("ShippingCountry")),
                ShippingCity = reader.GetString(reader.GetOrdinal("ShippingCity")),
                ShippingState = reader.IsDBNull(reader.GetOrdinal("ShippingState")) ? null : reader.GetString(reader.GetOrdinal("ShippingState")),
                ShippingStreet = reader.GetString(reader.GetOrdinal("ShippingStreet")),
                ShippingPostalCode = reader.IsDBNull(reader.GetOrdinal("ShippingPostalCode")) ? null : reader.GetString(reader.GetOrdinal("ShippingPostalCode"))
            });
        }

        return orders;
    }

    public async Task<List<OrderDTO>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetAllOrders", connection);

        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<OrderDTO> orders = new();

        while (await reader.ReadAsync(cancellationToken))
        {
            orders.Add(new OrderDTO
            {
                OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                AddressID = reader.GetInt32(reader.GetOrdinal("AddressID")),
                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
                ShippingPhone = reader.GetString(reader.GetOrdinal("ShippingPhone")),
                ShippingCountry = reader.GetString(reader.GetOrdinal("ShippingCountry")),
                ShippingCity = reader.GetString(reader.GetOrdinal("ShippingCity")),
                ShippingState = reader.IsDBNull(reader.GetOrdinal("ShippingState")) ? null : reader.GetString(reader.GetOrdinal("ShippingState")),
                ShippingStreet = reader.GetString(reader.GetOrdinal("ShippingStreet")),
                ShippingPostalCode = reader.IsDBNull(reader.GetOrdinal("ShippingPostalCode")) ? null : reader.GetString(reader.GetOrdinal("ShippingPostalCode"))
            });
        }

        return orders;
    }

    public async Task<List<OrderItemDTO>> GetOrderItemsAsync(int orderID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetOrderItems", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        List<OrderItemDTO> items = new();

        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new OrderItemDTO
            {
                OrderItemID = reader.GetInt32(reader.GetOrdinal("OrderItemID")),
                OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
            });
        }

        return items;
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderID, string status, string expectedStatus , CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_UpdateOrderStatus", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
        command.Parameters.Add("@ExpectedStatus", SqlDbType.NVarChar, 30).Value = expectedStatus;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
    }

    public async Task<bool> CancelOrderAsync(int orderID, int? userID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_CancelOrder", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderID;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value =  (object?)userID ?? DBNull.Value;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
    }
}