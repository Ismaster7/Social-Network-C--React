using Microsoft.EntityFrameworkCore;
using LoginSystem.src.Domain.Models;


namespace LoginSystem.src.Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }

        
    }
}