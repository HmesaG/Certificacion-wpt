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
        public DbSet<Empresa> Empresas { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is EcfDocument && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((EcfDocument)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added)
                {
                    ((EcfDocument)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── EcfDocument ───────────────────────────────────────────────────
            modelBuilder.Entity<EcfDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RncEmisor).IsRequired().HasMaxLength(11);
                entity.Property(e => e.NCF).IsRequired().HasMaxLength(13);
                entity.Property(e => e.TipoEcf).HasMaxLength(2);
                entity.Property(e => e.CanalEnvio).HasMaxLength(10);
                entity.Property(e => e.CodigoRespuestaDGII).HasMaxLength(10);
                entity.Property(e => e.EstadoRespuestaDGII).HasMaxLength(50);
                entity.Property(e => e.CodigoSeguridadeCF).HasMaxLength(6);
                entity.Property(e => e.MontoTotal).HasPrecision(18, 2);
                entity.Property(e => e.MontoImpuestoAdicional).HasPrecision(18, 2);
                entity.Property(e => e.MontoPeriodo).HasPrecision(18, 2);
                entity.Property(e => e.ValorPagar).HasPrecision(18, 2);

                // Indexes for frequent query patterns
                entity.HasIndex(e => e.RncEmisor)
                    .HasDatabaseName("IX_EcfDocuments_RncEmisor");
                entity.HasIndex(e => e.EstadoRespuestaDGII)
                    .HasDatabaseName("IX_EcfDocuments_Status");
                entity.HasIndex(e => e.TrackId)
                    .HasDatabaseName("IX_EcfDocuments_TrackId");
                entity.HasIndex(e => e.CreatedAt)
                    .HasDatabaseName("IX_EcfDocuments_CreatedAt");
                entity.HasIndex(e => new { e.RncEmisor, e.EstadoRespuestaDGII })
                    .HasDatabaseName("IX_EcfDocuments_RncEmisor_Status");

                // FK optional to Empresa (null = empresa por defecto de appsettings)
                entity.HasOne(e => e.Empresa)
                    .WithMany()
                    .HasForeignKey(e => e.EmpresaId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => e.EmpresaId)
                    .HasDatabaseName("IX_EcfDocuments_EmpresaId");
            });

            // ── Empresa ───────────────────────────────────────────────────────
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rnc).IsRequired().HasMaxLength(11);
                entity.Property(e => e.RazonSocial).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Ambiente).HasMaxLength(20).HasDefaultValue("Certification");
                entity.Property(e => e.CertificatePath).HasMaxLength(500);
                entity.Property(e => e.CertificatePassword).HasMaxLength(512);

                // RNC debe ser único por empresa
                entity.HasIndex(e => e.Rnc)
                    .IsUnique()
                    .HasDatabaseName("IX_Empresas_Rnc");
            });
        }
    }
}
