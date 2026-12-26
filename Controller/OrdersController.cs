using E_CommerceBusinessLayer.Exceptions;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    private int GetCurrentUserID()
    {
        string? value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(value, out int userID) || userID <= 0)
            throw new UnauthorizedException("Invalid user identity.");

        return userID;
    }


    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateOrder(CreateOrderRequestDTO request, CancellationToken cancellationToken)
    {
        int userID = GetCurrentUserID();

        int orderID = await _orderService.CreateOrderAsync(userID, request.AddressID, cancellationToken);

        return CreatedAtAction(
            nameof(GetOrderByID),
            new { id = orderID },
            new { OrderID = orderID });
    }



    //
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetOrderByID(int id, CancellationToken cancellationToken)
    {
        int userID = GetCurrentUserID();

        string role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        OrderDTO order = await _orderService.GetOrderByIDAsync(id, userID, role, cancellationToken);

        return Ok(order);
    }



    //
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders(CancellationToken cancellationToken)
    {
        int userID = GetCurrentUserID();

        List<OrderDTO> orders = await _orderService.GetOrdersByUserAsync(userID, cancellationToken);

        return Ok(orders);
    }



    //
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        List<OrderDTO> orders = await _orderService.GetAllOrdersAsync(cancellationToken);

        return Ok(orders);
    }



    //
    [HttpGet("{id:int}/items")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetOrderItems(int id, CancellationToken cancellationToken)
    {
        int userID = GetCurrentUserID();

        string role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

        List<OrderItemDTO> items = await _orderService.GetOrderItemsAsync(id, userID, role, cancellationToken);

        return Ok(items);
    }



    //
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusRequestDTO request, CancellationToken cancellationToken)
    {
        await _orderService.UpdateOrderStatusAsync(id, request.Status, cancellationToken);

        return NoContent();
    }



    //
    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> CancelOrder(int id, CancellationToken cancellationToken)
    {
        int userID = GetCurrentUserID();

        string role = User.IsInRole("Admin") ? "Admin" : "Customer";

        await _orderService.CancelOrderAsync(id, userID, role, cancellationToken);

        return NoContent();
    }
}