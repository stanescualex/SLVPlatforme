using Microsoft.EntityFrameworkCore;
using MyApp.Models;

namespace MyApp.Data
{
    public class AplicatieContext : DbContext
    {
        public AplicatieContext(DbContextOptions<AplicatieContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }





    }
}