using Microsoft.EntityFrameworkCore;
using CMCS.Models;

namespace CMCS.Data
{
    public class CmcsDbContext : DbContext
    {
        public CmcsDbContext(DbContextOptions<CmcsDbContext> options) : base(options) { }

        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<SupportingDocument> SupportingDocuments { get; set; }
        public DbSet<Approval> Approvals { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Decimal precision
            modelBuilder.Entity<Contract>().Property(c => c.HourlyRate).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Claim>().Property(c => c.HoursWorked).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Claim>().Property(c => c.HourlyRate).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Claim>().Property(c => c.TotalAmount).HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}
