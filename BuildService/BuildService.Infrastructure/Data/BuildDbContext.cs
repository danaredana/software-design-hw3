using BuildService.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace BuildService.Infrastructure.Data;

internal sealed class BuildDbContext(DbContextOptions<BuildDbContext> options) : DbContext(options)
{
    public DbSet<BuildReport> Reports => Set<BuildReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var report = modelBuilder.Entity<BuildReport>();
        report.ToTable("build_reports");
        report.HasKey(item => item.SubmissionId);
        report.Property(item => item.SubmissionId).ValueGeneratedNever();
        report.Property(item => item.Success);
        report.Property(item => item.Details).HasMaxLength(255);
        report.Property(item => item.CheckedAt);
    }
}
