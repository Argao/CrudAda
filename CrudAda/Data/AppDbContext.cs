using CrudAda.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudAda.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pokemon> Pokemons => Set<Pokemon>();
    public DbSet<Tipo> Tipos => Set<Tipo>();
}
