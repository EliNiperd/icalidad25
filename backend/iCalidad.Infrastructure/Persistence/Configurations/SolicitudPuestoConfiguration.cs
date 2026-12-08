using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class SolicitudPuestoConfiguration : IEntityTypeConfiguration<SolicitudPuesto>
    {
        public void Configure(EntityTypeBuilder<SolicitudPuesto> builder)
        {
            builder.ToTable("Doc_RSolicitudPuesto", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(sp => new { sp.IdSolicitud, sp.IdPuesto });

            builder.Property(sp => sp.IdSolicitud).HasColumnName("IdSolicitud");
            builder.Property(sp => sp.IdPuesto).HasColumnName("IdPuesto");
        }
    }
}
