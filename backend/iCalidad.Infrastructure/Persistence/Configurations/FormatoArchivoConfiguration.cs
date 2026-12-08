using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using iCalidad.Domain.Entities;

namespace iCalidad.Infrastructure.Persistence.Configurations
{
    public class FormatoArchivoConfiguration : IEntityTypeConfiguration<FormatoArchivo>
    {
        public void Configure(EntityTypeBuilder<FormatoArchivo> builder)
        {
            builder.ToTable("Doc_TFormatoArchivo", tb => tb.UseSqlOutputClause(false));

            builder.HasKey(f => new { f.IdFormatoArchivo, f.Extension });

            builder.Property(f => f.IdFormatoArchivo).HasColumnName("IdFormatoArchivo");
            builder.Property(f => f.NombreFormatoArchivo).HasColumnName("NombreFormatoArchivo").HasMaxLength(100);
            builder.Property(f => f.Extension).HasColumnName("Extension").HasMaxLength(20);
            builder.Property(f => f.Imagen).HasColumnName("Imagen").HasMaxLength(50);
            builder.Property(f => f.IdEstatusFormatoArchivo).HasColumnName("IdEstatusFormatoArchivo");
        }
    }
}
