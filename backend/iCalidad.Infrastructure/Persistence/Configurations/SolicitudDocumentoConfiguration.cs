using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class SolicitudDocumentoConfiguration : IEntityTypeConfiguration<SolicitudDocumento>
    {
        public void Configure(EntityTypeBuilder<SolicitudDocumento> builder)
        {
            builder.ToTable("Doc_TSolicitud", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(s => s.IdSolicitud);

            builder.Property(s => s.IdSolicitud)
                .HasColumnName("IdSolicitud");

            builder.Property(s => s.IdTipoDocumento)
                .HasColumnName("IdTipoDocumento");
        }
    }
}
