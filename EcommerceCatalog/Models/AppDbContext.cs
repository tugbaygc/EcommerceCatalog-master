using Microsoft.EntityFrameworkCore;

namespace ETicaretKatalog.Models
{
    // DbContext sınıfından miras alarak bunun bir veritabanı köprüsü olduğunu söylüyoruz
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Aşağıdaki her bir DbSet, veritabanında bir "Tabloya" karşılık gelir
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}