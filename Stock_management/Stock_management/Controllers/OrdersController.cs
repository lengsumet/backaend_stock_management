using Microsoft.AspNetCore.Mvc;
using Stock_management.BusinessFlow;

namespace Stock_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(OrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        var items = req.Items.Select(i => (i.ProductId, i.Count)).ToList();
        var (order, error) = await orderService.CreateAsync(items);
        if (error is not null) return BadRequest(new { message = error });
        return Ok(order);
    }

    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var (order, error) = await orderService.ConfirmAsync(id);
        if (error == "not_found") return NotFound();
        if (error is not null) return BadRequest(new { message = error });
        return Ok(order);
    }

    [HttpPost("{id}/payment")]
    public async Task<IActionResult> MarkPayment(int id)
    {
        var (order, error) = await orderService.PayAsync(id);
        if (error == "not_found") return NotFound();
        if (error is not null) return BadRequest(new { message = error });
        return Ok(order);
    }
}

public record OrderItemRequest(int ProductId, int Count);
public record CreateOrderRequest(List<OrderItemRequest> Items);
