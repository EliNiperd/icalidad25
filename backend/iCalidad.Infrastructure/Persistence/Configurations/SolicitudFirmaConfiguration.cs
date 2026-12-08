using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class SolicitudFirmaConfiguration : IEntityTypeConfiguration<SolicitudFirma>
    {
        public void Configure(EntityTypeBuilder<SolicitudFirma> builder)
        {
            builder.ToTable("Doc_RSolicitudFirma", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(sf => sf.IdPropuestaFirma);

            builder.Property(sf => sf.IdPropuestaFirma).HasColumnName("IdPropuestaFirma").ValueGeneratedOnAdd();
            builder.Property(sf => sf.IdSolicitud).HasColumnName("IdSolicitud");
            builder.Property(sf => sf.Cuenta).HasColumnName("Cuenta");
            builder.Property(sf => sf.IdActividadFirma).HasColumnName("IdActividadFirma");
            builder.Property(sf => sf.IdEmpleado).HasColumnName("IdEmpleado");
        }
    }
}
