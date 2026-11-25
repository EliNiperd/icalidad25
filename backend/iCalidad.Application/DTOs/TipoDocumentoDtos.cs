namespace iCalidad.Application.DTOs
{
    public class TipoDocumentoDto
    {
        public int IdTipoDocumento { get; set; }
        public string ClaveTipoDocumento { get; set; } = string.Empty;
        public string NombreTipoDocumento { get; set; } = string.Empty;
        public bool Registro { get; set; }
        public bool DocumentoExterno { get; set; }
        public bool DocumentoEsp { get; set; }
        public bool IdEstatusTipoDocumento { get; set; }
        public string Estatus => IdEstatusTipoDocumento ? "Activo" : "Inactivo";
        public bool Imprimir { get; set; }
        public bool GuardarComo { get; set; }
        public bool CodigoLibre { get; set; }
        public bool CodigoDependiente { get; set; }
        public bool CodigoPadre { get; set; }
        public int TiempoRevisionLimite { get; set; }
        public bool Proceso { get; set; }
        public int NumeroRevisionInicial { get; set; }
        public int? IdRevisionTecnica { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaActualiza { get; set; }
    }

    public class TipoDocumentoSimpleDto
    {
        public int IdTipoDocumento { get; set; }
        public string ClaveTipoDocumento { get; set; } = string.Empty;
        public string NombreTipoDocumento { get; set; } = string.Empty;
        public bool IdEstatusTipoDocumento { get; set; }
    }

    public class CreateTipoDocumentoRequest
    {
        public string ClaveTipoDocumento { get; set; } = string.Empty;
        public string NombreTipoDocumento { get; set; } = string.Empty;
        public bool IdEstatusTipoDocumento { get; set; } = true;
        public bool CodigoLibre { get; set; }
        public bool CodigoDependiente { get; set; }
        public bool CodigoPadre { get; set; }
        public int NumeroRevisionInicial { get; set; }
        public int TiempoRevisionLimite { get; set; } = 365;
        public bool Imprimir { get; set; }
        public bool GuardarComo { get; set; }
        public int? IdRevisionTecnica { get; set; }
        public bool Registro { get; set; }
        public bool DocumentoExterno { get; set; }
        public bool DocumentoEsp { get; set; }
        public bool Proceso { get; set; } = true;
    }

    public class UpdateTipoDocumentoRequest
    {
        public string ClaveTipoDocumento { get; set; } = string.Empty;
        public string NombreTipoDocumento { get; set; } = string.Empty;
        public bool IdEstatusTipoDocumento { get; set; } = true;
        public bool CodigoLibre { get; set; }
        public bool CodigoDependiente { get; set; }
        public bool CodigoPadre { get; set; }
        public int NumeroRevisionInicial { get; set; }
        public int TiempoRevisionLimite { get; set; } = 365;
        public bool Imprimir { get; set; }
        public bool GuardarComo { get; set; }
        public int? IdRevisionTecnica { get; set; }
        public bool Registro { get; set; }
        public bool DocumentoExterno { get; set; }
        public bool DocumentoEsp { get; set; }
        public bool Proceso { get; set; } = true;
    }

    public class TipoDocumentoResultDto
    {
        public int Resultado { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdTipoDocumento { get; set; }
    }
}
