namespace iCalidad.Application.DTOs
{
    public static class SolicitudConstantes
    {
        // Roles de Poder Documental (Gen_TRol)
        public const int RolPoderDocumentalAdmin = 2;
        public const int RolPoderDocumentalUsuario = 7;
        public const int RolRevisionForma = 10;
        public const int RolRevisionTecnica = 11;

        // Tipos de Solicitud (Doc_TTipoSolicitud)
        public const int TipoNuevoDocumento = 1;
        public const int TipoInactivacion = 2;
        public const int TipoModificacion = 3;
        public const int TipoRemision = 4;

        // Estatus de Solicitud (Doc_TEstatusSolicitud)
        public const int EstatusProceso = 1;
        public const int EstatusAceptada = 2;
        public const int EstatusRechazada = 3;

        // Estatus de Documento (Doc_TEstatusDocumento)
        public const int DocEstatusElaboracion = 1;
        public const int DocEstatusDistribuido = 3;
        public const int DocEstatusImplementado = 4;
        public const int DocEstatusRevision = 5;
        public const int DocEstatusBaja = 7;

        // Actividades de Firma (Doc_TActividadFirma)
        public const int ActividadElaboracion = 1;
        public const int ActividadRevisionForma = 2;
        public const int ActividadRevisionTecnica = 3;
        public const int ActividadRevision = 4;
        public const int ActividadAutorizacion = 5;

        public static string GetTipoSolicitudNombre(int? idTipo) => idTipo switch
        {
            TipoNuevoDocumento => "Nuevo Documento",
            TipoInactivacion => "Inactivación",
            TipoModificacion => "Modificación",
            TipoRemision => "Remisión",
            _ => "Desconocido"
        };

        public static string GetEstatusSolicitudNombre(int? idEstatus) => idEstatus switch
        {
            EstatusProceso => "En Proceso",
            EstatusAceptada => "Aceptada",
            EstatusRechazada => "Rechazada",
            _ => "Desconocido"
        };

        public static string GetActividadFirmaNombre(int? idActividad) => idActividad switch
        {
            ActividadElaboracion => "Elaboración",
            ActividadRevisionForma => "Revisión Forma",
            ActividadRevisionTecnica => "Revisión Técnica",
            ActividadRevision => "Revisión",
            ActividadAutorizacion => "Autorización",
            _ => "Actividad"
        };

        public static string GetEstatusDocumentoNombre(int? idEstatus) => idEstatus switch
        {
            DocEstatusElaboracion => "Elaboración",
            DocEstatusDistribuido => "Distribuido",
            DocEstatusImplementado => "Implementado",
            DocEstatusRevision => "Revisión",
            DocEstatusBaja => "Baja",
            _ => "Desconocido"
        };
    }

    public class SolicitudListItemDto
    {
        public int IdSolicitud { get; set; }
        public int NumeroSolicitud { get; set; }
        public string Folio { get; set; } = string.Empty;
        public int IdTipoSolicitud { get; set; }
        public string TipoSolicitudNombre { get; set; } = string.Empty;
        public int IdEstatusSolicitud { get; set; }
        public string EstatusSolicitudNombre { get; set; } = string.Empty;
        public int? IdDocumento { get; set; }
        public string NombreDocumento { get; set; } = string.Empty;
        public string? TipoDocumentoNombre { get; set; }
        public string? DepartamentoNombre { get; set; }
        public int? IdEmpleadoSolicitante { get; set; }
        public string SolicitanteNombre { get; set; } = string.Empty;
        public int Revision { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public string? AutorizadorNombre { get; set; }
        public string? Observacion { get; set; }
        public string? MotivoRechazo { get; set; }
    }

    public class SolicitudPuestoDto
    {
        public int IdPuesto { get; set; }
        public string NombrePuesto { get; set; } = string.Empty;
    }

    public class SolicitudFirmaDto
    {
        public int IdPropuestaFirma { get; set; }
        public int Cuenta { get; set; }
        public int IdActividadFirma { get; set; }
        public string ActividadFirmaNombre { get; set; } = string.Empty;
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
    }

    public class SolicitudDetailDto : SolicitudListItemDto
    {
        public int? IdNormativa { get; set; }
        public string? NormativaNombre { get; set; }
        public int? IdTipoDocumento { get; set; }
        public int? IdDepartamento { get; set; }
        public int? IdPuesto { get; set; }
        public string? PuestoResponsableNombre { get; set; }
        public int? IdEmpleado { get; set; }
        public string? EmpleadoResponsableNombre { get; set; }
        public int? IdFormatoArchivo { get; set; }
        public string? FormatoArchivoNombre { get; set; }
        public bool AplicaExamen { get; set; }
        public string? CodigoManual { get; set; }
        public int? IdDocReferencia { get; set; }
        public List<int> ProcesosIds { get; set; } = new();
        public List<SolicitudPuestoDto> PuestosDistribucion { get; set; } = new();
        public List<SolicitudFirmaDto> FirmasPropuestas { get; set; } = new();
    }

    public class SolicitudFirmaInputDto
    {
        public int IdActividadFirma { get; set; }
        public int IdEmpleado { get; set; }
    }

    public class CreateSolicitudRequest
    {
        public int IdTipoSolicitud { get; set; }
        public int? IdDocumento { get; set; }

        // Campos requeridos para Nuevo Documento (IdTipoSolicitud = 1)
        public int? IdNormativa { get; set; }
        public int? IdTipoDocumento { get; set; }
        public int? IdDepartamento { get; set; }
        public string? NombreDocumento { get; set; }
        public int? IdPuesto { get; set; }
        public int? IdEmpleado { get; set; }
        public int? IdFormatoArchivo { get; set; }
        public bool AplicaExamen { get; set; }
        public string? CodigoManual { get; set; }
        public int? IdDocReferencia { get; set; }
        public List<int> ProcesosIds { get; set; } = new();
        public List<int> PuestosDistribucionIds { get; set; } = new();
        public List<SolicitudFirmaInputDto> Firmas { get; set; } = new();

        // Justificación / Observación
        public string? Observacion { get; set; }
    }

    public class ApproveSolicitudRequest
    {
        public List<SolicitudFirmaInputDto>? FirmasAjustadas { get; set; }
    }

    public class RejectSolicitudRequest
    {
        public string MotivoRechazo { get; set; } = string.Empty;
    }

    public class SolicitudResultDto
    {
        public int Resultado { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdSolicitud { get; set; }
        public int? IdDocumento { get; set; }
        public string? Folio { get; set; }
    }

    public class FormatoArchivoSimpleDto
    {
        public int IdFormatoArchivo { get; set; }
        public string NombreFormatoArchivo { get; set; } = string.Empty;
        public string Extensiones { get; set; } = string.Empty;
    }

    public class DocumentoVigenteSimpleDto
    {
        public int IdDocumento { get; set; }
        public string NombreDocumento { get; set; } = string.Empty;
        public int? NumeroDocumento { get; set; }
        public string? CodigoManual { get; set; }
        public int RevisionDocumento { get; set; }
        public int IdEstatusDocumento { get; set; }
        public string EstatusDocumentoNombre { get; set; } = string.Empty;
        public int? IdTipoDocumento { get; set; }
        public string? TipoDocumentoNombre { get; set; }
    }

    public class EmpleadoFirmaOptionDto
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public string? Correo { get; set; }
    }

    public class TipoDocumentoReglasDto
    {
        public int IdTipoDocumento { get; set; }
        public string ClaveTipoDocumento { get; set; } = string.Empty;
        public string NombreTipoDocumento { get; set; } = string.Empty;
        public bool CodigoLibre { get; set; }
        public bool CodigoDependiente { get; set; }
        public bool Proceso { get; set; }
        public int? IdRevisionTecnica { get; set; }
        public int NumeroRevisionInicial { get; set; }
    }

    public class SolicitudCatalogosDto
    {
        public List<TipoDocumentoReglasDto> TiposDocumentos { get; set; } = new();
        public List<NormativaSimpleDto> Normativas { get; set; } = new();
        public List<DepartamentoSimpleDto> Departamentos { get; set; } = new();
        public List<PuestoSimpleDto> Puestos { get; set; } = new();
        public List<EmpleadoFirmaOptionDto> Empleados { get; set; } = new();
        public List<FormatoArchivoSimpleDto> FormatosArchivos { get; set; } = new();
        public List<ProcesoSimpleDto> Procesos { get; set; } = new();
        public List<DocumentoVigenteSimpleDto> DocumentosVigentes { get; set; } = new();
        public List<EmpleadoFirmaOptionDto> RevisoresForma { get; set; } = new();
        public List<EmpleadoFirmaOptionDto> RevisoresTecnicos { get; set; } = new();
    }

    public class ConfiguracionDocumentoDto
    {
        public int IdConfiguracionDocumento { get; set; }
        public int? CalificacionAprobatoria { get; set; }
        public int? VigenciaDocumento { get; set; }
        public bool AutoAprobarRemision { get; set; }
    }

    public class UpdateConfiguracionDocumentoRequest
    {
        public bool AutoAprobarRemision { get; set; }
    }
}
