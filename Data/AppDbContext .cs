using Microsoft.EntityFrameworkCore;
using SewStitchLab10.Models;

namespace SewStitchLab10.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProductModel> Products { get; set; }
    }
}