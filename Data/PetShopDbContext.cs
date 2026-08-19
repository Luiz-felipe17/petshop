using Microsoft.EntityFrameworkCore;
using _19._08.Models;

namespace _19._08.Data;

public class PetShopDbContext(DbContextOptions<PetShopDbContext> options) : DbContext(options)
{
    public DbSet<Animal> Animais => Set<Animal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>().Property(a => a.Nome).HasMaxLength(100);
        modelBuilder.Entity<Animal>().Property(a => a.Especie).HasMaxLength(50);
        modelBuilder.Entity<Animal>().Property(a => a.Raca).HasMaxLength(80);
    }
}
