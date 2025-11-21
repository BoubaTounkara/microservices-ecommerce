using Microsoft.EntityFrameworkCore;
using EC_Cart_Service.Models;

namespace EC_Cart_Service.Data
{
    public class CartDbContext : DbContext
    {
        public CartDbContext(DbContextOptions<CartDbContext> options) : base(options) { }

        public DbSet<CartItem> CartItems { get; set; }
    }
}
