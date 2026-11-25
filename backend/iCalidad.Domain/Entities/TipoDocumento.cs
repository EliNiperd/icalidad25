namespace iCalidad.Domain.Entities
{
    public class TipoDocumento
    {
        public int IdTipoDocumento { get; set; }
        public string? ClaveTipoDocumento { get; set; }
        public string? NombreTipoDocumento { get; set; }

        // Clasificación
        public bool? Registro { get; set; } = false;
        public bool? DocumentoExterno { get; set; } = false;
        public bool? DocumentoEsp { get; set; } = false;
        public bool? Proceso { get; set; } = true;

        // Estatus
        public bool? IdEstatusTipoDocumento { get; set; } = true;

        // Control de Distribución y Revisión
        public bool? Imprimir { get; set; } = false;
        public bool? GuardarComo { get; set; } = false;
        public int? TiempoRevisionLimite { get; set; } = 365;
        public int? IdRevisionTecnica { get; set; }

        // Reglas de Codificación
        public bool? CodigoLibre { get; set; } = false;
        public bool? CodigoDependiente { get; set; } = false;
        public bool? CodigoPadre { get; set; } = false;
        public int? NumeroRevisionInicial { get; set; } = 0;

        // Auditoría
        public int? IdEmpleadoAlta { get; set; }
        public DateTime? FechaAlta { get; set; }
        public int? IdEmpleadoActualiza { get; set; }
        public DateTime? FechaActualiza { get; set; }
    }
}
