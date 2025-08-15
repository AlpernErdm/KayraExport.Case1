using Microsoft.EntityFrameworkCore;
using ProductManager.API.Core.Entities;

namespace ProductManager.API.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; } = null!;
    }
}
