using Desafio.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<Tasks> Tasks { get; set; }
    
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tasks>()
            .Property(t => t.Priority)
            .HasConversion<string>();
        
        modelBuilder.Entity<Tasks>()
            .Property(t => t.Status)
            .HasConversion<string>();
    }
}