export const TIPO_SOLICITUD = {
  NUEVO: 1,
  INACTIVACION: 2,
  MODIFICACION: 3,
  REMISION: 4,
} as const;

export const ESTATUS_SOLICITUD = {
  PROCESO: 1,
  ACEPTADA: 2,
  RECHAZADA: 3,
} as const;

export const ACTIVIDAD_FIRMA = {
  ELABORACION: 1,
  REVISION_FORMA: 2,
  REVISION_TECNICA: 3,
  REVISION: 4,
  AUTORIZACION: 5,
} as const;

export interface SolicitudListItem {
  IdSolicitud: number;
  NumeroSolicitud: number;
  Folio: string;
  IdTipoSolicitud: number;
  TipoSolicitudNombre: string;
  IdEstatusSolicitud: number;
  EstatusSolicitudNombre: string;
  IdDocumento?: number | null;
  NombreDocumento: string;
  TipoDocumentoNombre?: string | null;
  DepartamentoNombre?: string | null;
  IdEmpleadoSolicitante?: number | null;
  SolicitanteNombre: string;
  Revision: number;
  FechaAlta?: string | null;
  FechaAutorizacion?: string | null;
  AutorizadorNombre?: string | null;
  Observacion?: string | null;
  MotivoRechazo?: string | null;
}

export interface SolicitudPuesto {
  IdPuesto: number;
  NombrePuesto: string;
}

export interface SolicitudFirma {
  IdPropuestaFirma: number;
  Cuenta: number;
  IdActividadFirma: number;
  ActividadFirmaNombre: string;
  IdEmpleado: number;
  NombreEmpleado: string;
}

export interface SolicitudDetail extends SolicitudListItem {
  IdNormativa?: number | null;
  NormativaNombre?: string | null;
  IdTipoDocumento?: number | null;
  IdDepartamento?: number | null;
  IdPuesto?: number | null;
  PuestoResponsableNombre?: string | null;
  IdEmpleado?: number | null;
  EmpleadoResponsableNombre?: string | null;
  IdFormatoArchivo?: number | null;
  FormatoArchivoNombre?: string | null;
  AplicaExamen: boolean;
  CodigoManual?: string | null;
  IdDocReferencia?: number | null;
  ProcesosIds: number[];
  PuestosDistribucion: SolicitudPuesto[];
  FirmasPropuestas: SolicitudFirma[];
}

export interface SolicitudFirmaInput {
  IdActividadFirma: number;
  IdEmpleado: number;
}

export interface CreateSolicitudPayload {
  IdTipoSolicitud: number;
  IdDocumento?: number | null;
  IdNormativa?: number | null;
  IdTipoDocumento?: number | null;
  IdDepartamento?: number | null;
  NombreDocumento?: string | null;
  IdPuesto?: number | null;
  IdEmpleado?: number | null;
  IdFormatoArchivo?: number | null;
  AplicaExamen?: boolean;
  CodigoManual?: string | null;
  IdDocReferencia?: number | null;
  ProcesosIds?: number[];
  PuestosDistribucionIds?: number[];
  Firmas?: SolicitudFirmaInput[];
  Observacion?: string | null;
}

export interface ApproveSolicitudPayload {
  FirmasAjustadas?: SolicitudFirmaInput[];
}

export interface SolicitudResult {
  Resultado: number;
  Mensaje: string;
  IdSolicitud?: number | null;
  IdDocumento?: number | null;
  Folio?: string | null;
}

export interface TipoDocumentoReglas {
  IdTipoDocumento: number;
  ClaveTipoDocumento: string;
  NombreTipoDocumento: string;
  CodigoLibre: boolean;
  CodigoDependiente: boolean;
  Proceso: boolean;
  IdRevisionTecnica?: number | null;
  NumeroRevisionInicial: number;
}

export interface FormatoArchivoSimple {
  IdFormatoArchivo: number;
  NombreFormatoArchivo: string;
  Extensiones: string;
}

export interface DocumentoVigenteSimple {
  IdDocumento: number;
  NombreDocumento: string;
  NumeroDocumento?: number | null;
  CodigoManual?: string | null;
  RevisionDocumento: number;
  IdEstatusDocumento: number;
  EstatusDocumentoNombre: string;
  IdTipoDocumento?: number | null;
  TipoDocumentoNombre?: string | null;
}

export interface EmpleadoFirmaOption {
  IdEmpleado: number;
  NombreEmpleado: string;
  Correo?: string | null;
}

export interface SolicitudCatalogos {
  TiposDocumentos: TipoDocumentoReglas[];
  Normativas: { IdNormativa: number; ClaveNormativa: string; NombreNormativa: string }[];
  Departamentos: { IdDepartamento: number; NombreDepartamento: string; IdGerencia: number }[];
  Puestos: { IdPuesto: number; NombrePuesto: string; IdDepartamento: number; NombreDepartamento: string }[];
  Empleados: EmpleadoFirmaOption[];
  FormatosArchivos: FormatoArchivoSimple[];
  Procesos: { IdProceso: number; ClaveProceso: string; NombreProceso: string }[];
  DocumentosVigentes: DocumentoVigenteSimple[];
  RevisoresForma: EmpleadoFirmaOption[];
  RevisoresTecnicos: EmpleadoFirmaOption[];
}

export interface ConfiguracionDocumento {
  IdConfiguracionDocumento: number;
  CalificacionAprobatoria?: number | null;
  VigenciaDocumento?: number | null;
  AutoAprobarRemision: boolean;
}
