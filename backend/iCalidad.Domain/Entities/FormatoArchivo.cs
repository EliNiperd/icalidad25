namespace iCalidad.Domain.Entities
{
    public class FormatoArchivo
    {
        public int IdFormatoArchivo { get; set; }
        public string? NombreFormatoArchivo { get; set; }
        public string Extension { get; set; } = string.Empty;
        public string? Imagen { get; set; }
        public bool? IdEstatusFormatoArchivo { get; set; } = true;
    }
}
