using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Models;

namespace MN2LManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<FacilityRequest> Requests { get; set; }
        public DbSet<Inventory> InventoryItems { get; set; }
    }
}