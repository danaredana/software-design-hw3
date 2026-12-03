using Microsoft.EntityFrameworkCore;
using StoreService.Entities.Models;

namespace StoreService.Infrastructure.Data;

internal sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Submission> Submissions => Set<Submission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var submission = modelBuilder.Entity<Submission>();
        submission.ToTable("submissions");
        submission.HasKey(item => item.Id);
        submission.Property(item => item.StudentId).HasMaxLength(128);
        submission.Property(item => item.AssignmentId).HasMaxLength(128);
        submission.Property(item => item.FileName).HasMaxLength(255);
        submission.Property(item => item.ReceivedAt);
        submission.Property(item => item.IdempotencyKey).HasMaxLength(128);
        submission.Property(item => item.FileHash).HasMaxLength(64);
        submission.HasIndex(item => item.IdempotencyKey).IsUnique();
        submission.HasIndex(item => new { item.AssignmentId, item.ReceivedAt });
    }
}
