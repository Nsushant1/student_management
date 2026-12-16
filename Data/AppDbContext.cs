using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data;

// DbContext = the bridge between C# code and MySQL.
// It knows which tables exist and translates LINQ queries into SQL.
public class AppDbContext : DbContext
{
    // ASP.NET Core injects the connection settings through this constructor.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Each DbSet<T> becomes a table named after the property ("Students").
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unique index on Email, so MySQL itself also rejects duplicates.
        // Our C# check gives a friendly error; this one is the safety net.
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();
    }
}
