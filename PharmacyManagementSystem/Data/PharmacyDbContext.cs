using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    // DbContext is the heart of Entity Framework. It maps C# classes to SQL tables.
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

        // Each DbSet represents a literal Table in the SQL database.
        public DbSet<User> Users { get; set; }
        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // OnModelCreating lets us use the "Fluent API" to configure database rules,
        // like unique columns, decimal precision, and Foreign Key relationships.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Entity 
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed Default Admin
            modelBuilder.Entity<User>().HasData(new User
            {
                UserId = 1,
                Name = "System Admin",
                Email = "admin@pharmacy.com",
                Contact = "0000000000",
                Role = UserRole.Admin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
            });
            
            // Decimal precision
            modelBuilder.Entity<Drug>()
                .Property(d => d.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.SubTotal)
                .HasColumnType("decimal(12,2)");

            // Relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Doctor)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Drug)
                .WithMany(d => d.OrderItems)
                .HasForeignKey(oi => oi.DrugId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Drug>()
                .HasOne(d => d.Supplier)
                .WithMany(s => s.Drugs)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Indexes
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.DoctorId);
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Status);
            modelBuilder.Entity<OrderItem>()
                .HasIndex(oi => oi.OrderId);
            modelBuilder.Entity<Drug>()
                .HasIndex(d => d.SupplierId);
        }
    }
}
