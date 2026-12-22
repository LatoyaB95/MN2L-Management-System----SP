using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MN2LManagementSystem.Models;
namespace MN2LManagementSystem.Data;
public class ApplicationDbContext : IdentityDbContext<UsersModel, IdentityRole, string>
{
 public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
 public DbSet<Category> Categories => Set<Category>();
 public DbSet<FacilityRequest> Requests => Set<FacilityRequest>();
 public DbSet<Inventory> InventoryItems => Set<Inventory>();
}
