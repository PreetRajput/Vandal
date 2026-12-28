using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vandal.testapi;
using Vandal.testapi.Models;
[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private VandalDBContext _context;
    public TestController(VandalDBContext context)
    {
        _context = context;
    }
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Test successful!");
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsAsync()
    {
        var products = await _context.Products.ToListAsync();

        foreach (var product in products)
        {
            await _context.Products
                .Where(p => p.Id == product.Id)
                .ToListAsync();
        }

        return Ok(products);
    }
    [HttpPost]
    public async Task<ActionResult<Product>> PostProductAsync([FromBody] Product product)
    {
        if(product == null || string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Product name is required.");
        }
        _context.Add(product);
        await _context.SaveChangesAsync();
        return Ok(product);
    }
}