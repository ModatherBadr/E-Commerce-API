using E_CommerceBusinessLayer.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace E_CommerceApiProject.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred. TraceId: {TraceId}", context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();

            var (statusCode, title) = ex switch
            {
                SqlException sqlEx when sqlEx.Number == 50001 => (StatusCodes.Status400BadRequest, "Invalid shipping address."),

                SqlException sqlEx when sqlEx.Number == 50002 => (StatusCodes.Status404NotFound, "Cart not found."),

                SqlException sqlEx when sqlEx.Number == 50003 => (StatusCodes.Status400BadRequest, "Cart is empty."),

                SqlException sqlEx when sqlEx.Number is 50004 or 50005 => (StatusCodes.Status409Conflict, "Insufficient stock or stock changed."),

                SqlException sqlEx when sqlEx.Number == 50006 => (StatusCodes.Status409Conflict, "Order not found or invalid status transition."),

                SqlException sqlEx when sqlEx.Number == 50007 => (StatusCodes.Status409Conflict, "Order cannot be cancelled."),

                SqlException sqlEx when sqlEx.Number == 50008 => (StatusCodes.Status404NotFound, "Order not found."),

                SqlException sqlEx when sqlEx.Number == 50009 => (StatusCodes.Status409Conflict, "Order not eligible for payment."),

                SqlException sqlEx when sqlEx.Number == 50010 => (StatusCodes.Status409Conflict, "Payment already exists."),

                SqlException sqlEx when sqlEx.Number == 50011 => (StatusCodes.Status409Conflict, "Paid orders cannot be cancelled."),

                SqlException sqlEx when sqlEx.Number is 50034 or 50035 => (StatusCodes.Status400BadRequest, "Invalid payment amount or method."),

                SqlException sqlEx when sqlEx.Number == 50012 => (StatusCodes.Status404NotFound, "Payment not found."),

                SqlException sqlEx when sqlEx.Number == 50013 => (StatusCodes.Status409Conflict, "Payment is not pending."),

                NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),

                BadRequestException => (StatusCodes.Status400BadRequest, "Bad Request"),

                UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),

                ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),

                ConflictException => (StatusCodes.Status409Conflict, "Conflict"),

                ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request"),

                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == 500 ? "An unexpected error occurred." : ex.Message,
                Instance = context.Request.Path
            };

            problemDetails.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken : context.RequestAborted);
        }
    }
}
