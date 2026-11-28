
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Data;
using VegetableStore.Api.Data;
using VegetableStore.Api.Models;
using VegetableStore.Api.Dtos.Orders;

namespace VegetableStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly VegetableStoreDbContext _context;

    public OrdersController(VegetableStoreDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderDto orderDto)
    {
        // 1. Get authenticated customer ID
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (customerId == null)
            return Unauthorized();

        // 2. Validate request
        if (orderDto == null ||
            orderDto.Items == null ||
            !orderDto.Items.Any())
        {
            return BadRequest("Order must contain at least one item.");
        }

        if (orderDto.Items.Any(item => item.Quantity <= 0))
        {
            return BadRequest("Quantity must be greater than zero.");
        }

        // 3. Get requested vegetable IDs
        var vegetableIds = orderDto.Items
            .Select(item => item.VegetableId)
            .ToList();

        if (vegetableIds.Distinct().Count() != vegetableIds.Count)
        {
            return BadRequest("Duplicate vegetables are not allowed.");
        }

        // 4. Retrieve vegetables from database
        var vegetables = await _context.Vegetables
            .Where(v => vegetableIds.Contains(v.Id))
            .ToListAsync();

        if (vegetables.Count != vegetableIds.Count)
        {
            return BadRequest("One or more vegetables do not exist.");
        }

        // 5. Build stock review
        var review = new OrderReviewDto();

        foreach (var item in orderDto.Items)
        {
            var vegetable = vegetables.First(
                v => v.Id == item.VegetableId);

            var finalQuantity = Math.Min(
                item.Quantity,
                vegetable.Quantity);

            if (finalQuantity < item.Quantity)
            {
                review.RequiresConfirmation = true;

                review.Messages.Add(
                    $"{vegetable.Name}: requested {item.Quantity} kg, " +
                    $"only {vegetable.Quantity} kg available.");
            }

            if (finalQuantity <= 0)
                continue;

            var subtotal = vegetable.Price * finalQuantity;

            review.Items.Add(new OrderReviewItemDto
            {
                VegetableId = vegetable.Id,
                VegetableName = vegetable.Name,
                UnitPrice = vegetable.Price,
                RequestedQuantity = item.Quantity,
                AvailableQuantity = vegetable.Quantity,
                FinalQuantity = finalQuantity,
                Subtotal = subtotal
            });

            review.TotalAmount += subtotal;
        }

        // 6. Return revised order if customer needs to review changes
        if (review.RequiresConfirmation)
        {
            return Ok(review);
        }

        // 7. Begin transaction and recheck stock
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            foreach (var item in review.Items)
            {
                var vegetable = vegetables.First(
                    v => v.Id == item.VegetableId);

                // Recheck stock before reducing it
                if (vegetable.Quantity < item.FinalQuantity)
                {
                    await transaction.RollbackAsync();

                    return Conflict(
                        "Stock changed. Please review your order again.");
                }

                vegetable.Quantity -= item.FinalQuantity;
            }

            // 8. Create order
            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = review.TotalAmount,
                Status = "Pending",
                DeliveryAddress = orderDto.DeliveryAddress
            };

            // 9. Create order items
            foreach (var item in review.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    VegetableId = item.VegetableId,
                    VegetableName = item.VegetableName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.AvailableQuantity,
                    Subtotal = item.Subtotal
                });
            }

            // 10. Save order and stock changes
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            // 11. Return saved order
            var response = new OrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                DeliveryAddress = order.DeliveryAddress,

                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        VegetableId = item.VegetableId,
                        VegetableName = item.VegetableName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        Subtotal = item.Subtotal
                    }).ToList()
            };

            return Ok(response);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        // 1. Get the authenticated customer's ID from JWT
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(customerId))
            return Unauthorized();

        // 2. Retrieve only this customer's orders
        var orders = await _context.Orders
            .Where(order => order.CustomerId == customerId)
            .Include(order => order.OrderItems)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();

        // 3. Convert database entities into response DTOs
        var response = orders.Select(order =>
            new OrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                DeliveryAddress = order.DeliveryAddress,

                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        VegetableId = item.VegetableId,
                        VegetableName = item.VegetableName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        Subtotal = item.Subtotal
                    }).ToList()
            }).ToList();

        // 4. Return the customer's order history
        return Ok(response);
    }
    // GET: api/Orders/admin/all
    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.OrderItems)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();

        var response = orders.Select(order => new
        {
            order.Id,
            order.CustomerId,

            CustomerName = order.Customer?.FullName ?? "Unknown Customer",
            CustomerEmail = order.Customer?.Email ?? "",
            CustomerPhone = order.Customer?.PhoneNumber ?? "",

            order.OrderDate,
            order.TotalAmount,
            order.Status,
            order.DeliveryAddress,

            Items = order.OrderItems.Select(item => new
            {
                item.VegetableId,
                item.VegetableName,
                item.UnitPrice,
                item.Quantity,
                item.Subtotal
            }).ToList()
        }).ToList();

        return Ok(response);
    }

    // PUT: api/Orders/admin/5/status
    [HttpPut("admin/{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        [FromBody] UpdateOrderStatusDto request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.Status))
        {
            return BadRequest("Please provide an order status.");
        }

        var allowedStatuses = new[]
        {
        "Pending",
        "Processing",
        "Shipped",
        "Delivered",
        "Cancelled"
    };

        var newStatus = allowedStatuses.FirstOrDefault(
            status => status.Equals(
                request.Status.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (newStatus == null)
        {
            return BadRequest("Invalid order status.");
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order == null)
            return NotFound("Order not found.");

        order.Status = newStatus;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Order status updated successfully.",
            OrderId = order.Id,
            Status = order.Status
        });
    }

}
