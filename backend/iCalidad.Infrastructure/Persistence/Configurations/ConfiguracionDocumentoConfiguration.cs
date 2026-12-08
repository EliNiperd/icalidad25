using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class ConfiguracionDocumentoConfiguration : IEntityTypeConfiguration<ConfiguracionDocumento>
    {
        public void Configure(EntityTypeBuilder<ConfiguracionDocumento> builder)
        {
            builder.ToTable("Doc_TConfiguracionDocumento", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(c => c.IdConfiguracionDocumento);

            builder.Property(c => c.IdConfiguracionDocumento)
                .HasColumnName("IdConfiguracionDocumento")
                .ValueGeneratedNever();

            builder.Property(c => c.CalificacionAprobatoria).HasColumnName("CalificacionAprobatoria");
            builder.Property(c => c.VigenciaDocumento).HasColumnName("VigenciaDocumento");
            builder.Property(c => c.AutoAprobarRemision).HasColumnName("AutoAprobarRemision");
        }
    }
}
