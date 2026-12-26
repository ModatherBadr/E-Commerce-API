using E_CommerceDataAccessLayer.DTOs;

public interface IOrderService
{
    Task<int> CreateOrderAsync(int userID, int addressID, CancellationToken cancellationToken = default);

    Task<OrderDTO> GetOrderByIDAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default);

    Task<List<OrderDTO>> GetOrdersByUserAsync(int userID, CancellationToken cancellationToken = default);

    Task<List<OrderDTO>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

    Task<List<OrderItemDTO>> GetOrderItemsAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default);

    Task UpdateOrderStatusAsync(int orderID, string status, CancellationToken cancellationToken = default);

    Task CancelOrderAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default);
}