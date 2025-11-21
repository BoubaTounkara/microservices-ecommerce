using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EC_Product_Service.Data;

using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EC_Product_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductDbContext _context;

        public ProductsController(ProductDbContext context)
        {
            _context = context;
        }

        // GET /api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            return await _context.Products.ToListAsync();
        }

        // GET /api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            return product;
        }
        // GET /api/products/mes-produits
        [Authorize(Roles = "Vendeur")]
        [HttpGet("mes-produits")]
        public async Task<ActionResult<IEnumerable<Product>>> GetMyProducts()
        {
            int vendeurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var produits = await _context.Products
                .Where(p => p.VendeurId == vendeurId)
                .ToListAsync();

            return Ok(produits);
        }

        // POST /api/products
        [Authorize(Roles = "Vendeur")]
        [HttpPost]
        public async Task<ActionResult<Product>> Add([FromBody] Product product)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            product.VendeurId = userId;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        // PUT /api/products/5
        [Authorize(Roles = "Vendeur")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updated)
        {
            if (id != updated.Id)
                return BadRequest();

            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return NotFound();

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (existing.VendeurId != userId)
                return Forbid();

            existing.Nom = updated.Nom;
            existing.Description = updated.Description;
            existing.Prix = updated.Prix;
            existing.ImageUrl = updated.ImageUrl;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/products/5
        [Authorize(Roles = "Vendeur")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (product.VendeurId != userId)
                return Forbid();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
