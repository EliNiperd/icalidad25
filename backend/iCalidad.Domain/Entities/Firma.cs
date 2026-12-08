namespace iCalidad.Domain.Entities
{
    public class Firma
    {
        public int IdTFirma { get; set; }
        public int? IdDocumento { get; set; }
        public int? IdEmpleado { get; set; }
        public DateTime? FechaAsignada { get; set; }
        public string? FirmaCodigo { get; set; }
        public int? IdActividadFirma { get; set; }
        public int? Aceptado { get; set; } = 0;
        public int? CuentaFirma { get; set; }
        public DateTime? FechaFirma { get; set; }
        public string? ComentarioRechazo { get; set; }
    }
}
