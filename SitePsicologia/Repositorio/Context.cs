using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Implementacoes;

namespace SitePsicologia.Repositorio
{
    public class Context : DbContext
    {

        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Paciente> pacientes { get; set; }
        public DbSet<Consulta> consultas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Consulta>()
                .HasOne(p => p.Paciente)
                .WithMany(c => c.Consultas)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
