using Microsoft.EntityFrameworkCore;
using Tarboosh.Data.Entities;

namespace Tarboosh.Data;

/// <summary>
/// EF Core context over the live EFA12025 database.
/// READ-ONLY by construction: no-tracking queries, and SaveChanges throws.
/// The SQL login used by the trial app should also be db_datareader-only,
/// so writes are impossible at the server even if code tried.
/// </summary>
public sealed class EfaDbContext : DbContext
{
    public EfaDbContext(DbContextOptions<EfaDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Account", "dbo");
            entity.HasKey(a => a.Code);
            entity.Property(a => a.Code).HasColumnName("a_code").HasMaxLength(15);
            entity.Property(a => a.Name).HasColumnName("a_name").HasMaxLength(255);
            entity.Property(a => a.NameEng).HasColumnName("a_name_eng").HasMaxLength(255);
            entity.Property(a => a.ParentCode).HasColumnName("A_Parent").HasMaxLength(12);
            entity.Property(a => a.Level).HasColumnName("A_Level");
            entity.Property(a => a.TypeCode).HasColumnName("ac_type").HasMaxLength(10);
            entity.Property(a => a.ClassType).HasColumnName("ClassType");
            entity.Property(a => a.IsDebit).HasColumnName("Dr");
            entity.Property(a => a.IsClosed).HasColumnName("ac_close");
            entity.Property(a => a.SortOrder).HasColumnName("Acc_Sort");
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
        => throw new InvalidOperationException(
            "Tarboosh.Data is read-only against EFA12025. Writes need a separate, approved phase.");

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        => throw new InvalidOperationException(
            "Tarboosh.Data is read-only against EFA12025. Writes need a separate, approved phase.");
}
