
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Models;
using MN2LManagementSystem.ViewModels;

namespace MN2LManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<UsersModel, IdentityRole, string>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<FacilityRequest> Requests { get; set; }

        public DbSet<Inventory> InventoryItems { get; set; }
    }
}
