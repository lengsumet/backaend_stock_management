using Microsoft.AspNetCore.Mvc;
using Stock_management.BusinessFlow;

namespace Stock_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await productService.GetAllAsync());
}
