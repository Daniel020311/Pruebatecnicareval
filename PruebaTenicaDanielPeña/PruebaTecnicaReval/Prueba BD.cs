using Microsoft.EntityFrameworkCore;
using UserManagementApp.Models;

namespace UserManagementApp.Data
{
    public class ApplicationDbContext : ApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {  
        }
        public DbSet<User> Users { get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(Entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsResquired().HasMaxLength(50);
                entity.Property(e => e.FirstName).IsResquired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsResquired().HasMaxLength(100);
                entity.Property(e => e.Email).IsResquired();
                entity.Property(e => e.Password).IsResquired();
                entity.Property(e => e.PhoneNumber).IsResquired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdateAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });
        }


    }
}