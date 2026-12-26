using E_CommerceDataAccessLayer.DTOs;

public interface IOrderData
{
    Task<int> CreateOrderAsync(int userID, int addressID, CancellationToken cancellationToken = default);

    Task<OrderDTO?> GetOrderByIDAsync(int orderID, int? userID, CancellationToken cancellationToken = default);

    Task<List<OrderDTO>> GetOrdersByUserAsync(int userID, CancellationToken cancellationToken = default);

    Task<List<OrderDTO>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

    Task<List<OrderItemDTO>> GetOrderItemsAsync(int orderID, CancellationToken cancellationToken = default);

    Task<bool> UpdateOrderStatusAsync(int orderID, string status, string expectedStatus, CancellationToken cancellationToken = default);

    Task<bool> CancelOrderAsync(int orderID, int? userID, CancellationToken cancellationToken = default);
}