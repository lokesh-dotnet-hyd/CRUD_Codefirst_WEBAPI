using Microsoft.EntityFrameworkCore;

namespace CRUD_Codefirst_WEBAPI.Models
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } 
    }
}
