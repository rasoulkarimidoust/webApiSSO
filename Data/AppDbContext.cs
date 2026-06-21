using Microsoft.EntityFrameworkCore;
using webApiSSO.Models;

namespace webApiSSO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ایجاد ایندکس یکتا برای شماره موبایل
            modelBuilder.Entity<User>()
                .HasIndex(u => u.MobileNumber)
                .IsUnique();
        }
    }
}