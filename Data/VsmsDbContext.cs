using Microsoft.EntityFrameworkCore;
using EmployeeApp.Models;

namespace EmployeeApp.Data
{
    public class VsmsDbContext : DbContext
    {
        public VsmsDbContext(DbContextOptions<VsmsDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeeMaster> Employees { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure precise decimal scales for decimal columns
            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.ToTable("a00_empmst");

                entity.Property(e => e.EmpId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.AppThresholdFrom)
                    .HasPrecision(18, 2);

                entity.Property(e => e.AppThresholdTo)
                    .HasPrecision(18, 2);
            });
        }
    }
}
