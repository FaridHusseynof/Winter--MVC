using Microsoft.EntityFrameworkCore;
using Winter__MVC.Models;

namespace Winter__MVC.Data
{
    public class WinterDbContext : DbContext
    {
        public WinterDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Category> categories { get; set; }
        public DbSet<Summary> summary { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<ProductImage> productImages { get; set; }
    }
}
