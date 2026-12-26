using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Exceptions;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer.DTOs;
public class OrderService : IOrderService
{
    private readonly IOrderData _orderData;
    public OrderService(IOrderData orderData)
    {
        _orderData = orderData;
    }

    public async Task<int> CreateOrderAsync(int userID, int addressID,CancellationToken cancellationToken = default)
    {
        if (userID <= 0)
            throw new BadRequestException("Invalid user ID.");

        if (addressID <= 0)
            throw new BadRequestException("Invalid address ID.");

        return await _orderData.CreateOrderAsync(
            userID,
            addressID,
            cancellationToken);
    }

    public async Task<OrderDTO> GetOrderByIDAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default)
    {
        if (orderID <= 0 || userID <= 0)
            throw new BadRequestException("Invalid ID.");

        var order = await _orderData.GetOrderByIDAsync(orderID, userID, cancellationToken);

        if (order == null)
            throw new NotFoundException("Order not found.");

        if (role != "Admin" && order.UserID != userID)
            throw new ForbiddenException("You cannot access this order.");

        return order;
    }

    public async Task<List<OrderDTO>> GetOrdersByUserAsync(int userID, CancellationToken cancellationToken = default)
    {
        if (userID <= 0)
            throw new BadRequestException("Invalid user ID.");

        return await _orderData.GetOrdersByUserAsync(userID, cancellationToken);
    }

    public async Task<List<OrderDTO>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await _orderData.GetAllOrdersAsync(cancellationToken);
    }

    public async Task<List<OrderItemDTO>> GetOrderItemsAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default)
    {
        await GetOrderByIDAsync(orderID, userID, role, cancellationToken);

        return await _orderData.GetOrderItemsAsync(orderID, cancellationToken);
    }

    public async Task UpdateOrderStatusAsync(int orderID, string status, CancellationToken cancellationToken = default)
    {
        if (orderID <= 0)
            throw new BadRequestException("Invalid order ID.");

        if (string.IsNullOrWhiteSpace(status))
            throw new BadRequestException("Status is required.");

        string[] allowedStatuses =
        {
        "Confirmed",
        "Processing",
        "Shipped",
        "Delivered"
    };

        if (!allowedStatuses.Contains(status))
            throw new BadRequestException("Invalid order status.");

        var order = await _orderData.GetOrderByIDAsync(orderID, null, cancellationToken);

        if (order == null)
            throw new NotFoundException("Order not found.");

        bool validTransition = (order.Status, status) switch
        {
            ("Pending", "Confirmed") => true,
            ("Confirmed", "Processing") => true,
            ("Processing", "Shipped") => true,
            ("Shipped", "Delivered") => true,
            _ => false
        };

        if (!validTransition)
            throw new ConflictException("Invalid order status transition.");

        bool success = await _orderData.UpdateOrderStatusAsync(
            orderID,
            status,
            order.Status,
            cancellationToken);

        if (!success)
            throw new ConflictException("Order update failed.");
    }

    public async Task CancelOrderAsync(int orderID, int userID, string role, CancellationToken cancellationToken = default)
    {
        if (orderID <= 0 || userID <= 0)
            throw new BadRequestException("Invalid ID.");

        if (role != "Customer" && role != "Admin")
            throw new ForbiddenException("You cannot cancel orders.");

        int? ownerID = role == "Admin" ? null : userID;

        var order = await _orderData.GetOrderByIDAsync(orderID, ownerID, cancellationToken);

        if (order == null)
            throw new NotFoundException("Order not found.");

        if (order.Status != "Pending" && order.Status != "Confirmed")
            throw new ConflictException("This order cannot be cancelled.");

        bool success = await _orderData.CancelOrderAsync(orderID, ownerID, cancellationToken);

        if (!success)
            throw new ConflictException("Order cancellation failed.");
    }

}