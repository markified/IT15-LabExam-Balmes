using IT15_LabExam_Balmes.Models;
using Microsoft.EntityFrameworkCore;

namespace IT15_LabExam_Balmes.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Payroll> Payrolls => Set<Payroll>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.DailyRate).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.Property(p => p.DaysWorked).HasPrecision(5, 2);
            entity.Property(p => p.Deduction).HasPrecision(18, 2);
            entity.Property(p => p.GrossPay).HasPrecision(18, 2);
            entity.Property(p => p.NetPay).HasPrecision(18, 2);

            entity.HasOne(p => p.Employee)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}