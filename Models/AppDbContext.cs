using EFCoreCodeFirstDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreCodeFirstDemo
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"data source=PAVILIONAERO\SQLEXPRESS;database=ECommerceCodeFirstDB;integrated security=true;trustservercertificate=true;");
        }
    }
}
