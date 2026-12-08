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

            builder.Property(s => s.IdSolicitud).HasColumnName("IdSolicitud").ValueGeneratedOnAdd();
            builder.Property(s => s.NumeroSolicitud).HasColumnName("NumeroSolicitud");
            builder.Property(s => s.IdTipoSolicitud).HasColumnName("IdTipoSolicitud");
            builder.Property(s => s.IdEmpleadoSolicitante).HasColumnName("IdEmpleadoSolicitante");
            builder.Property(s => s.IdDocumento).HasColumnName("IdDocumento");
            builder.Property(s => s.IdNormativa).HasColumnName("IdNormativa");
            builder.Property(s => s.IdTipoDocumento).HasColumnName("IdTipoDocumento");
            builder.Property(s => s.IdDepartamento).HasColumnName("IdDepartamento");
            builder.Property(s => s.IdRequisito).HasColumnName("IdRequisito");
            builder.Property(s => s.NombreDocumento).HasColumnName("NombreDocumento").HasMaxLength(500);
            builder.Property(s => s.IdPuesto).HasColumnName("IdPuesto");
            builder.Property(s => s.IdEmpleado).HasColumnName("IdEmpleado");
            builder.Property(s => s.Revision).HasColumnName("Revision");
            builder.Property(s => s.Observacion).HasColumnName("Observacion");
            builder.Property(s => s.IdFormatoArchivo).HasColumnName("IdFormatoArchivo");
            builder.Property(s => s.FechaAlta).HasColumnName("FechaAlta");
            builder.Property(s => s.FechaAutorizacion).HasColumnName("FechaAutorizacion");
            builder.Property(s => s.IdEmpleadoAutorizo).HasColumnName("IdEmpleadoAutorizo");
            builder.Property(s => s.IdEstatusSolicitud).HasColumnName("IdEstatusSolicitud");
            builder.Property(s => s.IdProceso).HasColumnName("IdProceso").HasColumnType("xml");
            builder.Property(s => s.AplicaExamen).HasColumnName("AplicaExamen");
            builder.Property(s => s.CodigoManual).HasColumnName("CodigoManual").HasMaxLength(100);
            builder.Property(s => s.IdDocReferencia).HasColumnName("IdDocReferencia");
            builder.Property(s => s.MotivoRechazo).HasColumnName("MotivoRechazo").HasMaxLength(1000);
        }
    }
}
