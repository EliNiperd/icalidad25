using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class FirmaHistorialConfiguration : IEntityTypeConfiguration<FirmaHistorial>
    {
        public void Configure(EntityTypeBuilder<FirmaHistorial> builder)
        {
            builder.ToTable("Doc_TFirmaHistorial", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(fh => fh.IdTFirma);

            builder.Property(fh => fh.IdTFirma).HasColumnName("IdTFirma").ValueGeneratedOnAdd();
            builder.Property(fh => fh.IdDocumento).HasColumnName("IdDocumento");
            builder.Property(fh => fh.RevisionDocumento).HasColumnName("RevisionDocumento");
            builder.Property(fh => fh.IdEmpleado).HasColumnName("IdEmpleado");
            builder.Property(fh => fh.NombreEmpleado).HasColumnName("NombreEmpleado");
            builder.Property(fh => fh.FechaAsignada).HasColumnName("FechaAsignada");
            builder.Property(fh => fh.FirmaCodigo).HasColumnName("Firma").HasMaxLength(100);
            builder.Property(fh => fh.IdActividadFirma).HasColumnName("IdActividadFirma");
            builder.Property(fh => fh.Aceptado).HasColumnName("Aceptado");
            builder.Property(fh => fh.CuentaFirma).HasColumnName("CuentaFirma");
            builder.Property(fh => fh.FechaFirma).HasColumnName("FechaFirma");
            builder.Property(fh => fh.ComentarioRechazo).HasColumnName("ComentarioRechazo");
        }
    }
}
