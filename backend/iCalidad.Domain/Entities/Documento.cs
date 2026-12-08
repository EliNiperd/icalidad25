namespace iCalidad.Domain.Entities
{
    public class Documento
    {
        public int IdDocumento { get; set; }
        public int? IdNormativa { get; set; }
        public int? IdTipoDocumento { get; set; }
        public int? IdDepartamento { get; set; }
        public string? IdProceso { get; set; }
        public int? NumeroDocumento { get; set; }
        public int? IdDocReferencia { get; set; }
        public int? IdEstatusDocumento { get; set; } = 1;
        public string? NombreDocumento { get; set; }
        public DateTime? FechaAplicacion { get; set; }
        public DateTime? FechaDistribucion { get; set; }
        public DateTime? FechaReemision { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public DateTime? FechaRevision { get; set; }
        public int? RevisionDocumento { get; set; } = 0;
        public int? IdPuesto { get; set; }
        public int? IdEmpleado { get; set; }
        public int? IdFormatoArchivo { get; set; }
        public int? IdEstatusDocumentoAnterior { get; set; }
        public int? AplicaExamen { get; set; } = 0;
        public string? CodigoManual { get; set; }
        public int? IdDocumentoAnterior { get; set; }

        // Auditoría
        public int? IdEmpleadoAlta { get; set; }
        public DateTime? FechaAltaDocumento { get; set; }
        public int? IdEmpleadoActualiza { get; set; }
        public DateTime? FechaActualiza { get; set; }
    }
}
