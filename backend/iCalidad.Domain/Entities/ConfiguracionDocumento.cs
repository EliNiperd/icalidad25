namespace iCalidad.Domain.Entities
{
    public class ConfiguracionDocumento
    {
        public int IdConfiguracionDocumento { get; set; }
        public int? CalificacionAprobatoria { get; set; }
        public int? VigenciaDocumento { get; set; }
        public bool AutoAprobarRemision { get; set; } = false;
    }
}
