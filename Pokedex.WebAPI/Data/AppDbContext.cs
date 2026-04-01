using Microsoft.EntityFrameworkCore;
using Pokedex.WebAPI.Models;

namespace Pokedex.WebAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Users { get; set; }

    public DbSet<Pokemon> PkPokemon { get; set; }

    public DbSet<Moves> PkMoves { get; set; }

    public DbSet<Favorito> PkFavoritos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PK composta de favoritos
        modelBuilder.Entity<Favorito>()
            .HasKey(f => new { f.IdUsuario, f.IdPoke });

        // UNIQUE (pkpokemonid, slot)
        modelBuilder.Entity<Moves>()
            .HasIndex(m => new { m.PkPokemonId, m.Slot })
            .IsUnique();

        // CHECK EV TOTAL <= 510
        modelBuilder.Entity<Pokemon>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_EV_Total",
                "\"EvHP\" + \"EvAtt\" + \"EvDef\" + \"EvSpA\" + \"EvSpd\" + \"EvSpe\" <= 510"
            ));
    }
}