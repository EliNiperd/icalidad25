using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class TipoDocumentoConfiguration : IEntityTypeConfiguration<TipoDocumento>
    {
        public void Configure(EntityTypeBuilder<TipoDocumento> builder)
        {
            builder.ToTable("Doc_TTipoDocumento", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(t => t.IdTipoDocumento);

            builder.Property(t => t.IdTipoDocumento)
                .HasColumnName("IdTipoDocumento");

            builder.Property(t => t.ClaveTipoDocumento)
                .HasColumnName("ClaveTipoDocumento")
                .HasMaxLength(20);

            builder.Property(t => t.NombreTipoDocumento)
                .HasColumnName("NombreTipoDocumento")
                .HasMaxLength(100);

            builder.Property(t => t.Registro)
                .HasColumnName("Registro");

            builder.Property(t => t.DocumentoExterno)
                .HasColumnName("DocumentoExterno");

            builder.Property(t => t.DocumentoEsp)
                .HasColumnName("DocumentoEsp");

            builder.Property(t => t.IdEstatusTipoDocumento)
                .HasColumnName("IdEstatusTipoDocumento");

            builder.Property(t => t.Imprimir)
                .HasColumnName("Imprimir");

            builder.Property(t => t.GuardarComo)
                .HasColumnName("GuardarComo");

            builder.Property(t => t.CodigoLibre)
                .HasColumnName("CodigoLibre");

            builder.Property(t => t.CodigoDependiente)
                .HasColumnName("CodigoDependiente");

            builder.Property(t => t.CodigoPadre)
                .HasColumnName("CodigoPadre");

            builder.Property(t => t.TiempoRevisionLimite)
                .HasColumnName("TiempoRevisionLimite");

            builder.Property(t => t.Proceso)
                .HasColumnName("Proceso");

            builder.Property(t => t.NumeroRevisionInicial)
                .HasColumnName("NumeroRevisionInicial");

            builder.Property(t => t.IdRevisionTecnica)
                .HasColumnName("IdRevisionTecnica");

            builder.Property(t => t.IdEmpleadoAlta)
                .HasColumnName("IdEmpleadoAlta");

            builder.Property(t => t.FechaAlta)
                .HasColumnName("FechaAlta");

            builder.Property(t => t.IdEmpleadoActualiza)
                .HasColumnName("IdEmpleadoActualiza");

            builder.Property(t => t.FechaActualiza)
                .HasColumnName("FechaActualiza");
        }
    }
}
