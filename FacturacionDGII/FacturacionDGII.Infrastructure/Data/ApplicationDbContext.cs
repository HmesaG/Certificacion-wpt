using Microsoft.EntityFrameworkCore;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<EcfDocument> EcfDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<EcfDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RncEmisor).IsRequired().HasMaxLength(11);
                entity.Property(e => e.NCF).IsRequired().HasMaxLength(13);
                entity.Property(e => e.TipoEcf).IsRequired().HasMaxLength(2);
                entity.Property(e => e.CanalEnvio).HasMaxLength(10);
                entity.Property(e => e.CodigoRespuestaDGII).HasMaxLength(10);
                entity.Property(e => e.EstadoRespuestaDGII).HasMaxLength(50);
                entity.Property(e => e.CodigoSeguridadeCF).HasMaxLength(6);
                entity.Property(e => e.MontoTotal).HasPrecision(18, 2);
            });
        }
    }
}
