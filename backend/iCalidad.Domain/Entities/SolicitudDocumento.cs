namespace iCalidad.Domain.Entities
{
    public class SolicitudDocumento
    {
        public int IdSolicitud { get; set; }
        public int? NumeroSolicitud { get; set; }
        public int? IdTipoSolicitud { get; set; } = 1;
        public int? IdEmpleadoSolicitante { get; set; }
        public int? IdDocumento { get; set; }
        public int? IdNormativa { get; set; }
        public int? IdTipoDocumento { get; set; }
        public int? IdDepartamento { get; set; }
        public int? IdRequisito { get; set; }
        public string? NombreDocumento { get; set; }
        public int? IdPuesto { get; set; }
        public int? IdEmpleado { get; set; }
        public int? Revision { get; set; } = 0;
        public string? Observacion { get; set; }
        public int? IdFormatoArchivo { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public int? IdEmpleadoAutorizo { get; set; }
        public int? IdEstatusSolicitud { get; set; } = 1;
        public string? IdProceso { get; set; }
        public int? AplicaExamen { get; set; } = 0;
        public string? CodigoManual { get; set; }
        public int? IdDocReferencia { get; set; }
        public string? MotivoRechazo { get; set; }
    }
}
