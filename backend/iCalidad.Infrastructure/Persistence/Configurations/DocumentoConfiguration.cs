using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
    {
        public void Configure(EntityTypeBuilder<Documento> builder)
        {
            builder.ToTable("Doc_TDocumento", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(d => d.IdDocumento);

            builder.Property(d => d.IdDocumento)
                .HasColumnName("IdDocumento");

            builder.Property(d => d.IdTipoDocumento)
                .HasColumnName("IdTipoDocumento");
        }
    }
}
