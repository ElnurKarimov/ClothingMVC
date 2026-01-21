using ClothingMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClothingMVC.Data
{
    public class ClothingDbContext : IdentityDbContext<AppUser>
    {
        public ClothingDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Clothing> Clothings { get; set; }
    }
}
