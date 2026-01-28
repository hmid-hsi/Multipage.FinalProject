using Microsoft.EntityFrameworkCore;
using Multipage.MVC.Models.DomainModels.ProductAggregate;

namespace Multipage.MVC.Models
{
    public class OnlineShopDbContext : DbContext
    {
        public OnlineShopDbContext()
        {

        }

        public OnlineShopDbContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Product>? Product { get; set; }
    }
}
