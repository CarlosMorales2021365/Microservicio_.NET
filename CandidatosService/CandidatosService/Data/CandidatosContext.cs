using Microsoft.EntityFrameworkCore;
using CandidatosService.Models;

namespace CandidatosService.Data
{
    public class CandidatosContext : DbContext
    {
        public CandidatosContext(DbContextOptions<CandidatosContext> options)
            : base(options)
        {
        }

        public DbSet<Candidato> Candidatos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Candidato>(entity =>
            {
                entity.HasKey(e => e.Codigo); // Clave primaria string
                entity.Property(e => e.Codigo)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Direccion)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.FechaNacimiento)
                      .IsRequired()
                      .HasMaxLength(10); // dd-MM-yyyy → 10 caracteres
            });
        }
    }
}