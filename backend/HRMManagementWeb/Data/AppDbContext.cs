using HRMManagementWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace HRMManagementWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Department).HasMaxLength(100);
                entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.Email).IsUnique();

                entity.HasData(
                    new Employee { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Department = "Engineering", Salary = 75000m, HireDate = new DateTime(2022, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                    new Employee { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Department = "Marketing", Salary = 65000m, HireDate = new DateTime(2021, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
                    new Employee { Id = 3, Name = "Alice Johnson", Email = "alice.johnson@example.com", Department = "Finance", Salary = 80000m, HireDate = new DateTime(2020, 3, 20, 0, 0, 0, DateTimeKind.Utc) }
                );
            });
        }
    }
}
