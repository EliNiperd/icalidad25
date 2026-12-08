namespace iCalidad.Domain.Entities
{
    public class SolicitudFirma
    {
        public int IdPropuestaFirma { get; set; }
        public int? IdSolicitud { get; set; }
        public int? Cuenta { get; set; }
        public int? IdActividadFirma { get; set; }
        public int? IdEmpleado { get; set; }
    }
}
