using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class FirmaConfiguration : IEntityTypeConfiguration<Firma>
    {
        public void Configure(EntityTypeBuilder<Firma> builder)
        {
            builder.ToTable("Doc_TFirma", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(f => f.IdTFirma);

            builder.Property(f => f.IdTFirma).HasColumnName("IdTFirma").ValueGeneratedOnAdd();
            builder.Property(f => f.IdDocumento).HasColumnName("IdDocumento");
            builder.Property(f => f.IdEmpleado).HasColumnName("IdEmpleado");
            builder.Property(f => f.FechaAsignada).HasColumnName("FechaAsignada");
            builder.Property(f => f.FirmaCodigo).HasColumnName("Firma").HasMaxLength(100);
            builder.Property(f => f.IdActividadFirma).HasColumnName("IdActividadFirma");
            builder.Property(f => f.Aceptado).HasColumnName("Aceptado");
            builder.Property(f => f.CuentaFirma).HasColumnName("CuentaFirma");
            builder.Property(f => f.FechaFirma).HasColumnName("FechaFirma");
            builder.Property(f => f.ComentarioRechazo).HasColumnName("ComentarioRechazo");
        }
    }
}
