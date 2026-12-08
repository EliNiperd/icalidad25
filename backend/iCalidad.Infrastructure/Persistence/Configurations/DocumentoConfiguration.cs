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

            builder.Property(d => d.IdDocumento).HasColumnName("IdDocumento").ValueGeneratedOnAdd();
            builder.Property(d => d.IdNormativa).HasColumnName("IdNormativa");
            builder.Property(d => d.IdTipoDocumento).HasColumnName("IdTipoDocumento");
            builder.Property(d => d.IdDepartamento).HasColumnName("IdDepartamento");
            builder.Property(d => d.IdProceso).HasColumnName("IdProceso").HasColumnType("xml");
            builder.Property(d => d.NumeroDocumento).HasColumnName("NumeroDocumento");
            builder.Property(d => d.IdDocReferencia).HasColumnName("IdDocReferencia");
            builder.Property(d => d.IdEstatusDocumento).HasColumnName("IdEstatusDocumento");
            builder.Property(d => d.NombreDocumento).HasColumnName("NombreDocumento").HasMaxLength(500);
            builder.Property(d => d.FechaAplicacion).HasColumnName("FechaAplicacion");
            builder.Property(d => d.FechaDistribucion).HasColumnName("FechaDistribucion");
            builder.Property(d => d.FechaReemision).HasColumnName("FechaReemision");
            builder.Property(d => d.FechaProgramada).HasColumnName("FechaProgramada");
            builder.Property(d => d.FechaRevision).HasColumnName("FechaRevision");
            builder.Property(d => d.RevisionDocumento).HasColumnName("RevisionDocumento");
            builder.Property(d => d.IdPuesto).HasColumnName("IdPuesto");
            builder.Property(d => d.IdEmpleado).HasColumnName("IdEmpleado");
            builder.Property(d => d.IdFormatoArchivo).HasColumnName("IdFormatoArchivo");
            builder.Property(d => d.IdEstatusDocumentoAnterior).HasColumnName("IdEstatusDocumentoAnterior");
            builder.Property(d => d.AplicaExamen).HasColumnName("AplicaExamen");
            builder.Property(d => d.CodigoManual).HasColumnName("CodigoManual").HasMaxLength(100);
            builder.Property(d => d.IdDocumentoAnterior).HasColumnName("IdDocumentoAnterior");
            builder.Property(d => d.IdEmpleadoAlta).HasColumnName("IdEmpleadoAlta");
            builder.Property(d => d.FechaAltaDocumento).HasColumnName("FechaAltaDocumento");
            builder.Property(d => d.IdEmpleadoActualiza).HasColumnName("IdEmpleadoActualiza");
            builder.Property(d => d.FechaActualiza).HasColumnName("FechaActualiza");
        }
    }
}
