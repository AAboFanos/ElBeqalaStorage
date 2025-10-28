using Microsoft.EntityFrameworkCore;
using ElBeqalaStorage.Models;
using ElbeqalaStorage.Models;

namespace ElBeqalaStorage.Data {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        }

        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Sale> Sales { get; set; }
    }
}