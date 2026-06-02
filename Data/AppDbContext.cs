using EventManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Microsoft.Data.Sqlite binds DbType.Guid as a binary BLOB, but manually-inserted
        // values and EF Core's default TEXT storage class don't match in SQLite comparisons.
        // HasConversion<string>() ensures both stored values and WHERE parameters are TEXT.
        modelBuilder.Entity<Event>()
            .Property(e => e.Id)
            .HasConversion<string>();

        modelBuilder.Entity<Registration>()
            .Property(r => r.Id)
            .HasConversion<string>();

        modelBuilder.Entity<Registration>()
            .Property(r => r.EventId)
            .HasConversion<string>();

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Registrations)
            .WithOne(r => r.Event)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
