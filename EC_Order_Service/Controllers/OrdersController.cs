using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EC_Order_Service.Data;
using EC_Order_Service.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace EC_Order_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderDbContext _context;
        private readonly HttpClient _productClient;
        private readonly HttpClient _cartClient;

        public OrdersController(OrderDbContext context, IHttpClientFactory factory)
        {
            _context = context;
            _productClient = factory.CreateClient("ProductService");
            _cartClient = factory.CreateClient("CartService");
        }

        // ✅ NOUVEAU : POST /api/orders/from-cart
        [Authorize]
        [HttpPost("from-cart")]
        public async Task<IActionResult> CreateOrderFromCart()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cartResponse = await _cartClient.GetAsync("/api/cart");
            if (!cartResponse.IsSuccessStatusCode)
                return BadRequest("Erreur lors de la récupération du panier.");

            var cartItems = await cartResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();
            if (cartItems == null || !cartItems.Any())
                return BadRequest("Le panier est vide.");

            var order = new Order
            {
                UserId = userId,
                DateCommande = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in cartItems)
            {
                var prodResponse = await _productClient.GetAsync($"/api/products/{item.ProductId}");
                if (!prodResponse.IsSuccessStatusCode)
                    return BadRequest($"Produit ID {item.ProductId} introuvable.");

                var product = await prodResponse.Content.ReadFromJsonAsync<ProductDto>();

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    NomProduit = product!.Nom,
                    Prix = product.Prix,
                    Quantite = item.Quantite
                });

                total += product.Prix * item.Quantite;
            }

            order.Total = total;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            await _cartClient.DeleteAsync("/api/cart/clear"); // vide le panier après commande

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        // GET /api/orders
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                .ToListAsync();
        }

        // GET /api/orders/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.UserId != userId)
                return Forbid();

            return order;
        }

        // POST /api/orders (manuel)
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] Order order)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            order.UserId = userId;
            order.DateCommande = DateTime.UtcNow;
            order.Total = order.Items.Sum(i => i.Prix * i.Quantite);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        // PUT /api/orders/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] Order updated)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (id != updated.Id)
                return BadRequest();

            var existing = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (existing == null)
                return NotFound();

            if (existing.UserId != userId)
                return Forbid();

            existing.Items = updated.Items;
            existing.Total = updated.Items.Sum(i => i.Prix * i.Quantite);
            existing.DateCommande = updated.DateCommande;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PATCH /api/orders/{id}
        [Authorize]
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchOrder(int id, [FromBody] Order patch)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.UserId != userId)
                return Forbid();

            if (patch.Items != null && patch.Items.Any())
            {
                order.Items = patch.Items;
                order.Total = patch.Items.Sum(i => i.Prix * i.Quantite);
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/orders/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            if (order.UserId != userId)
                return Forbid();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Petits DTO pour désérialisation
        private class ProductDto
        {
            public int Id { get; set; }
            public string Nom { get; set; } = "";
            public decimal Prix { get; set; }
        }

        private class CartItemDto
        {
            public int ProductId { get; set; }
            public int Quantite { get; set; }
        }
    }
}
