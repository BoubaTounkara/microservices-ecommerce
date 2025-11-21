using Microsoft.EntityFrameworkCore;
using EC_Auth_Service.Models;

namespace EC_Auth_Service.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
