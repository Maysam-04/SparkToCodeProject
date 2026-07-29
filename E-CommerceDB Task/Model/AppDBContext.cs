using E_CommerceDB_Task.Model;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceDB_Task;

public class AppDbContext: DbContext
{
    public DbSet<Category>Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
    
    public DbSet<UserPhoneNum> UserPhoneNums { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    public DbSet<OrderProduct> OrderProd { get; set; }
    
    public DbSet<Review> Reviews { get; set; }




    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var password = Environment.GetEnvironmentVariable("SQL_PASSWORD");

        options.UseSqlServer(
            $"Server=localhost,1433;Database=AppDB;User Id=sa;Password={password};TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderProduct>()
                .HasKey(op => new { op.OrderId, op.ProductId });
        }
    }

