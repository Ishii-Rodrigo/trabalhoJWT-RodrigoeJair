using Microsoft.EntityFrameworkCore;
using SecureApp.Models;
using SecureApp.Interfaces;

namespace SecureApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Filtro global para o delete lógico (consultas ignoram usuários deletados)
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        base.OnModelCreating(modelBuilder);
    }

    // Sobrescrevendo o SaveChanges para aplicar o delete lógico automaticamente
    public override int SaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted))
        {
            if (entry.Entity is ISoftDelete entity)
            {
                entry.State = EntityState.Modified;
                entity.IsDeleted = true;
            }
        }
        return base.SaveChanges();
    }
}