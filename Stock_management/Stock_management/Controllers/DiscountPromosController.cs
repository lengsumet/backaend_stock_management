using Microsoft.AspNetCore.Mvc;
using Stock_management.BusinessFlow;

namespace Stock_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscountPromosController(DiscountPromoService promoService) : ControllerBase
{
    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] ValidatePromoRequest req)
    {
        var promo = await promoService.GetByCodeAsync(req.Code);
        if (promo is null) return NotFound(new { message = "Invalid or expired promo code" });
        return Ok(new { valid = true, code = promo.Code, percent = promo.Percent });
    }

    [HttpPost("apply")]
    public async Task<IActionResult> Apply([FromBody] ApplyPromoRequest req)
    {
        var (success, error) = await promoService.ApplyToOrderListAsync(req.OrderListId, req.PromoCode);
        if (!success) return error == "OrderList not found" ? NotFound(new { message = error }) : Conflict(new { message = error });
        return Ok(new { message = "Promo applied" });
    }
}

public record ValidatePromoRequest(string Code);
public record ApplyPromoRequest(int OrderListId, string PromoCode);
