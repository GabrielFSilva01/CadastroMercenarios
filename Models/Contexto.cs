using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CadastroMercenarios.Models
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }

        public DbSet<Mercenario> Mercenarios { get; set; }
        public DbSet<Missao> Missoes { get; set; }
        public DbSet<Equipamentos> Equipamentos { get; set; }
        public DbSet<TipoArma> TipoArmas { get; set; }
        public DbSet<Armas> Armas { get; set; }
    }
    }

