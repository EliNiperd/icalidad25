using System.Net;
using System.Text;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.DTOs;
using iCalidad.Domain.Entities;

namespace iCalidad.Application.Services
{
    public class SolicitudService : ISolicitudService
    {
        private readonly IApplicationDbContext _context;
        private readonly IEmailService? _emailService;
        private readonly ILogger<SolicitudService>? _logger;

        public SolicitudService(
            IApplicationDbContext context,
            IEmailService? emailService = null,
            ILogger<SolicitudService>? logger = null)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<bool> HasRoleAsync(int idEmpleado, int idRol)
        {
            if (idEmpleado <= 0) return false;
            return await _context.EmpleadosRoles
                .AsNoTracking()
                .AnyAsync(er => er.IdEmpleado == idEmpleado && er.IdRol == idRol);
        }

        public Task<PagedResult<SolicitudListItemDto>> GetMisSolicitudesAsync(
            int idEmpleadoSolicitante,
            string? query = null,
            int? idTipoSolicitud = null,
            int? idEstatusSolicitud = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = "FechaAlta",
            string? sortOrder = "DESC")
        {
            return GetPagedInternalAsync(
                idEmpleadoSolicitante,
                query,
                idTipoSolicitud,
                idEstatusSolicitud,
                pageNumber,
                pageSize,
                sortBy,
                sortOrder);
        }

        public Task<PagedResult<SolicitudListItemDto>> GetAdminSolicitudesAsync(
            string? query = null,
            int? idTipoSolicitud = null,
            int? idEstatusSolicitud = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = "FechaAlta",
            string? sortOrder = "DESC")
        {
            return GetPagedInternalAsync(
                null,
                query,
                idTipoSolicitud,
                idEstatusSolicitud,
                pageNumber,
                pageSize,
                sortBy,
                sortOrder);
        }

        private async Task<PagedResult<SolicitudListItemDto>> GetPagedInternalAsync(
            int? filterSolicitanteId,
            string? query,
            int? idTipoSolicitud,
            int? idEstatusSolicitud,
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder)
        {
            var safePageNumber = pageNumber < 1 ? 1 : pageNumber;
            var safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

            var baseQuery = _context.SolicitudesDocumentos.AsNoTracking().AsQueryable();

            if (filterSolicitanteId.HasValue)
            {
                baseQuery = baseQuery.Where(s => s.IdEmpleadoSolicitante == filterSolicitanteId.Value);
            }

            if (idTipoSolicitud.HasValue && idTipoSolicitud.Value > 0)
            {
                baseQuery = baseQuery.Where(s => s.IdTipoSolicitud == idTipoSolicitud.Value);
            }

            if (idEstatusSolicitud.HasValue && idEstatusSolicitud.Value > 0)
            {
                baseQuery = baseQuery.Where(s => s.IdEstatusSolicitud == idEstatusSolicitud.Value);
            }

            // Enriquecer nombres desde catálogos relacionados para búsqueda y presentación
            var empleadosMap = await _context.Empleados.AsNoTracking()
                .ToDictionaryAsync(e => e.IdEmpleado, e => e.NombreEmpleado.Trim());
            var tiposDocMap = await _context.TiposDocumentos.AsNoTracking()
                .ToDictionaryAsync(t => t.IdTipoDocumento, t => (t.NombreTipoDocumento ?? string.Empty).Trim());
            var deptosMap = await _context.Departamentos.AsNoTracking()
                .ToDictionaryAsync(d => d.IdDepartamento, d => (d.NombreDepartamento ?? string.Empty).Trim());
            var docsMap = await _context.Documentos.AsNoTracking()
                .ToDictionaryAsync(d => d.IdDocumento, d => (d.NombreDocumento ?? string.Empty).Trim());

            var rawList = await baseQuery.ToListAsync();

            var items = rawList.Select(s =>
            {
                var docName = !string.IsNullOrWhiteSpace(s.NombreDocumento)
                    ? s.NombreDocumento.Trim()
                    : (s.IdDocumento.HasValue && docsMap.TryGetValue(s.IdDocumento.Value, out var dn) ? dn : string.Empty);

                var numSol = s.NumeroSolicitud ?? s.IdSolicitud;
                var anio = (s.FechaAlta ?? DateTime.UtcNow).Year;

                return new SolicitudListItemDto
                {
                    IdSolicitud = s.IdSolicitud,
                    NumeroSolicitud = numSol,
                    Folio = $"SOL-{anio}-{numSol:D4}",
                    IdTipoSolicitud = s.IdTipoSolicitud ?? SolicitudConstantes.TipoNuevoDocumento,
                    TipoSolicitudNombre = SolicitudConstantes.GetTipoSolicitudNombre(s.IdTipoSolicitud),
                    IdEstatusSolicitud = s.IdEstatusSolicitud ?? SolicitudConstantes.EstatusProceso,
                    EstatusSolicitudNombre = SolicitudConstantes.GetEstatusSolicitudNombre(s.IdEstatusSolicitud),
                    IdDocumento = s.IdDocumento,
                    NombreDocumento = docName,
                    TipoDocumentoNombre = s.IdTipoDocumento.HasValue && tiposDocMap.TryGetValue(s.IdTipoDocumento.Value, out var tn) ? tn : null,
                    DepartamentoNombre = s.IdDepartamento.HasValue && deptosMap.TryGetValue(s.IdDepartamento.Value, out var dpn) ? dpn : null,
                    IdEmpleadoSolicitante = s.IdEmpleadoSolicitante,
                    SolicitanteNombre = s.IdEmpleadoSolicitante.HasValue && empleadosMap.TryGetValue(s.IdEmpleadoSolicitante.Value, out var sn) ? sn : "N/D",
                    Revision = s.Revision ?? 0,
                    FechaAlta = s.FechaAlta,
                    FechaAutorizacion = s.FechaAutorizacion,
                    AutorizadorNombre = s.IdEmpleadoAutorizo.HasValue && empleadosMap.TryGetValue(s.IdEmpleadoAutorizo.Value, out var an) ? an : null,
                    Observacion = s.Observacion,
                    MotivoRechazo = s.MotivoRechazo
                };
            }).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim();
                items = items.Where(x =>
                    x.Folio.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.NombreDocumento.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.SolicitanteNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.TipoSolicitudNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.EstatusSolicitudNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    (x.Observacion != null && x.Observacion.Contains(q, StringComparison.OrdinalIgnoreCase)));
            }

            var isDesc = string.Equals(sortOrder, "DESC", StringComparison.OrdinalIgnoreCase);
            items = (sortBy?.ToLowerInvariant()) switch
            {
                "numerosolicitud" or "folio" => isDesc
                    ? items.OrderByDescending(x => x.FechaAlta?.Year ?? 0).ThenByDescending(x => x.NumeroSolicitud)
                    : items.OrderBy(x => x.FechaAlta?.Year ?? 0).ThenBy(x => x.NumeroSolicitud),
                "nombredocumento" => isDesc
                    ? items.OrderByDescending(x => x.NombreDocumento)
                    : items.OrderBy(x => x.NombreDocumento),
                "tiposolicitud" or "idtiposolicitud" => isDesc
                    ? items.OrderByDescending(x => x.TipoSolicitudNombre)
                    : items.OrderBy(x => x.TipoSolicitudNombre),
                "estatus" or "idestatussolicitud" => isDesc
                    ? items.OrderByDescending(x => x.IdEstatusSolicitud)
                    : items.OrderBy(x => x.IdEstatusSolicitud),
                "solicitante" => isDesc
                    ? items.OrderByDescending(x => x.SolicitanteNombre)
                    : items.OrderBy(x => x.SolicitanteNombre),
                _ => isDesc
                    ? items.OrderByDescending(x => x.FechaAlta ?? DateTime.MinValue).ThenByDescending(x => x.IdSolicitud)
                    : items.OrderBy(x => x.FechaAlta ?? DateTime.MinValue).ThenBy(x => x.IdSolicitud)
            };

            var totalRecords = items.Count();
            var paged = items
                .Skip((safePageNumber - 1) * safePageSize)
                .Take(safePageSize)
                .ToList();

            return new PagedResult<SolicitudListItemDto>
            {
                Items = paged,
                TotalRecords = totalRecords,
                PageNumber = safePageNumber,
                PageSize = safePageSize
            };
        }

        public async Task<SolicitudDetailDto?> GetByIdAsync(int idSolicitud, int currentUserId, bool isAdmin)
        {
            var s = await _context.SolicitudesDocumentos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdSolicitud == idSolicitud);

            if (s == null) return null;

            if (!isAdmin && s.IdEmpleadoSolicitante != currentUserId)
            {
                return null;
            }

            var empleadosMap = await _context.Empleados.AsNoTracking()
                .ToDictionaryAsync(e => e.IdEmpleado, e => e.NombreEmpleado.Trim());

            string? normativaNombre = null;
            if (s.IdNormativa.HasValue)
            {
                normativaNombre = await _context.Normativas.AsNoTracking()
                    .Where(n => n.IdNormativa == s.IdNormativa.Value)
                    .Select(n => n.NombreNormativa)
                    .FirstOrDefaultAsync();
            }

            string? tipoDocNombre = null;
            if (s.IdTipoDocumento.HasValue)
            {
                tipoDocNombre = await _context.TiposDocumentos.AsNoTracking()
                    .Where(t => t.IdTipoDocumento == s.IdTipoDocumento.Value)
                    .Select(t => t.NombreTipoDocumento)
                    .FirstOrDefaultAsync();
            }

            string? deptoNombre = null;
            if (s.IdDepartamento.HasValue)
            {
                deptoNombre = await _context.Departamentos.AsNoTracking()
                    .Where(d => d.IdDepartamento == s.IdDepartamento.Value)
                    .Select(d => d.NombreDepartamento)
                    .FirstOrDefaultAsync();
            }

            string? puestoNombre = null;
            if (s.IdPuesto.HasValue)
            {
                puestoNombre = await _context.Puestos.AsNoTracking()
                    .Where(p => p.IdPuesto == s.IdPuesto.Value)
                    .Select(p => p.NombrePuesto)
                    .FirstOrDefaultAsync();
            }

            string? formatoNombre = null;
            if (s.IdFormatoArchivo.HasValue && s.IdFormatoArchivo.Value > 0)
            {
                formatoNombre = await _context.FormatosArchivos.AsNoTracking()
                    .Where(f => f.IdFormatoArchivo == s.IdFormatoArchivo.Value)
                    .Select(f => f.NombreFormatoArchivo)
                    .FirstOrDefaultAsync();
            }

            var docNombre = !string.IsNullOrWhiteSpace(s.NombreDocumento) ? s.NombreDocumento.Trim() : string.Empty;
            if (string.IsNullOrEmpty(docNombre) && s.IdDocumento.HasValue)
            {
                docNombre = (await _context.Documentos.AsNoTracking()
                    .Where(d => d.IdDocumento == s.IdDocumento.Value)
                    .Select(d => d.NombreDocumento)
                    .FirstOrDefaultAsync())?.Trim() ?? string.Empty;
            }

            var puestosIds = await _context.SolicitudesPuestos.AsNoTracking()
                .Where(sp => sp.IdSolicitud == s.IdSolicitud)
                .Select(sp => sp.IdPuesto)
                .ToListAsync();

            var puestosMap = await _context.Puestos.AsNoTracking()
                .Where(p => puestosIds.Contains(p.IdPuesto))
                .ToDictionaryAsync(p => p.IdPuesto, p => (p.NombrePuesto ?? string.Empty).Trim());

            var firmasRaw = await _context.SolicitudesFirmas.AsNoTracking()
                .Where(sf => sf.IdSolicitud == s.IdSolicitud)
                .OrderBy(sf => sf.Cuenta ?? sf.IdActividadFirma ?? 0)
                .ThenBy(sf => sf.IdPropuestaFirma)
                .ToListAsync();

            // Para solicitudes de Modificación que aún no tienen firmas propuestas propias,
            // mostrar la ruta actual del documento (Doc_TFirma) para que el Admin pueda revisarla o ajustarla.
            List<SolicitudFirmaDto> firmasDtos;
            if (firmasRaw.Count > 0)
            {
                firmasDtos = firmasRaw.Select(f => new SolicitudFirmaDto
                {
                    IdPropuestaFirma = f.IdPropuestaFirma,
                    Cuenta = f.Cuenta ?? 0,
                    IdActividadFirma = f.IdActividadFirma ?? 0,
                    ActividadFirmaNombre = SolicitudConstantes.GetActividadFirmaNombre(f.IdActividadFirma),
                    IdEmpleado = f.IdEmpleado ?? 0,
                    NombreEmpleado = f.IdEmpleado.HasValue && empleadosMap.TryGetValue(f.IdEmpleado.Value, out var en) ? en : "N/D"
                }).ToList();
            }
            else if (s.IdTipoSolicitud == SolicitudConstantes.TipoModificacion && s.IdDocumento.HasValue)
            {
                var docFirmas = await _context.Firmas.AsNoTracking()
                    .Where(f => f.IdDocumento == s.IdDocumento.Value)
                    .OrderBy(f => f.CuentaFirma ?? f.IdActividadFirma ?? 0)
                    .ThenBy(f => f.IdTFirma)
                    .ToListAsync();

                firmasDtos = docFirmas.Select(f => new SolicitudFirmaDto
                {
                    IdPropuestaFirma = f.IdTFirma,
                    Cuenta = f.CuentaFirma ?? 0,
                    IdActividadFirma = f.IdActividadFirma ?? 0,
                    ActividadFirmaNombre = SolicitudConstantes.GetActividadFirmaNombre(f.IdActividadFirma),
                    IdEmpleado = f.IdEmpleado ?? 0,
                    NombreEmpleado = f.IdEmpleado.HasValue && empleadosMap.TryGetValue(f.IdEmpleado.Value, out var en) ? en : "N/D"
                }).ToList();
            }
            else
            {
                firmasDtos = new List<SolicitudFirmaDto>();
            }

            var numSol = s.NumeroSolicitud ?? s.IdSolicitud;
            var anio = (s.FechaAlta ?? DateTime.UtcNow).Year;

            return new SolicitudDetailDto
            {
                IdSolicitud = s.IdSolicitud,
                NumeroSolicitud = numSol,
                Folio = $"SOL-{anio}-{numSol:D4}",
                IdTipoSolicitud = s.IdTipoSolicitud ?? SolicitudConstantes.TipoNuevoDocumento,
                TipoSolicitudNombre = SolicitudConstantes.GetTipoSolicitudNombre(s.IdTipoSolicitud),
                IdEstatusSolicitud = s.IdEstatusSolicitud ?? SolicitudConstantes.EstatusProceso,
                EstatusSolicitudNombre = SolicitudConstantes.GetEstatusSolicitudNombre(s.IdEstatusSolicitud),
                IdDocumento = s.IdDocumento,
                NombreDocumento = docNombre,
                IdNormativa = s.IdNormativa,
                NormativaNombre = normativaNombre?.Trim(),
                IdTipoDocumento = s.IdTipoDocumento,
                TipoDocumentoNombre = tipoDocNombre?.Trim(),
                IdDepartamento = s.IdDepartamento,
                DepartamentoNombre = deptoNombre?.Trim(),
                IdPuesto = s.IdPuesto,
                PuestoResponsableNombre = puestoNombre?.Trim(),
                IdEmpleado = s.IdEmpleado,
                EmpleadoResponsableNombre = s.IdEmpleado.HasValue && empleadosMap.TryGetValue(s.IdEmpleado.Value, out var respN) ? respN : null,
                IdEmpleadoSolicitante = s.IdEmpleadoSolicitante,
                SolicitanteNombre = s.IdEmpleadoSolicitante.HasValue && empleadosMap.TryGetValue(s.IdEmpleadoSolicitante.Value, out var solN) ? solN : "N/D",
                IdFormatoArchivo = s.IdFormatoArchivo,
                FormatoArchivoNombre = formatoNombre?.Trim(),
                Revision = s.Revision ?? 0,
                FechaAlta = s.FechaAlta,
                FechaAutorizacion = s.FechaAutorizacion,
                AutorizadorNombre = s.IdEmpleadoAutorizo.HasValue && empleadosMap.TryGetValue(s.IdEmpleadoAutorizo.Value, out var autN) ? autN : null,
                Observacion = s.Observacion,
                MotivoRechazo = s.MotivoRechazo,
                AplicaExamen = (s.AplicaExamen ?? 0) == 1,
                CodigoManual = s.CodigoManual,
                IdDocReferencia = s.IdDocReferencia,
                ProcesosIds = ParseProcesosXml(s.IdProceso),
                PuestosDistribucion = puestosIds.Select(pid => new SolicitudPuestoDto
                {
                    IdPuesto = pid,
                    NombrePuesto = puestosMap.TryGetValue(pid, out var pn) ? pn : $"Puesto #{pid}"
                }).ToList(),
                FirmasPropuestas = firmasDtos
            };
        }

        public async Task<SolicitudCatalogosDto> GetCatalogosCreacionAsync()
        {
            var tipos = await _context.TiposDocumentos.AsNoTracking()
                .Where(t => t.IdEstatusTipoDocumento == true)
                .OrderBy(t => t.NombreTipoDocumento)
                .Select(t => new TipoDocumentoReglasDto
                {
                    IdTipoDocumento = t.IdTipoDocumento,
                    ClaveTipoDocumento = (t.ClaveTipoDocumento ?? string.Empty).Trim(),
                    NombreTipoDocumento = (t.NombreTipoDocumento ?? string.Empty).Trim(),
                    CodigoLibre = t.CodigoLibre ?? false,
                    CodigoDependiente = t.CodigoDependiente ?? false,
                    Proceso = t.Proceso ?? true,
                    IdRevisionTecnica = t.IdRevisionTecnica,
                    NumeroRevisionInicial = t.NumeroRevisionInicial ?? 0
                })
                .ToListAsync();

            var normativas = await _context.Normativas.AsNoTracking()
                .Where(n => n.IdEstatusNormativa)
                .OrderBy(n => n.NombreNormativa)
                .Select(n => new NormativaSimpleDto
                {
                    IdNormativa = n.IdNormativa,
                    ClaveNormativa = (n.ClaveNormativa ?? string.Empty).Trim(),
                    NombreNormativa = (n.NombreNormativa ?? string.Empty).Trim(),
                    IdEstatusNormativa = n.IdEstatusNormativa
                })
                .ToListAsync();

            var departamentos = await _context.Departamentos.AsNoTracking()
                .Where(d => d.IdEstatusDepartamento == true)
                .OrderBy(d => d.NombreDepartamento)
                .Select(d => new DepartamentoSimpleDto
                {
                    IdDepartamento = d.IdDepartamento,
                    NombreDepartamento = (d.NombreDepartamento ?? string.Empty).Trim(),
                    IdGerencia = d.IdGerencia
                })
                .ToListAsync();

            var deptosMap = departamentos.ToDictionary(d => d.IdDepartamento, d => d.NombreDepartamento);

            var puestosRaw = await _context.Puestos.AsNoTracking()
                .Where(p => p.IdEstatusPuesto)
                .OrderBy(p => p.NombrePuesto)
                .ToListAsync();

            var puestos = puestosRaw.Select(p => new PuestoSimpleDto
            {
                IdPuesto = p.IdPuesto,
                NombrePuesto = (p.NombrePuesto ?? string.Empty).Trim(),
                IdDepartamento = p.IdDepartamento ?? 0,
                NombreDepartamento = p.IdDepartamento.HasValue && deptosMap.TryGetValue(p.IdDepartamento.Value, out var dn) ? dn : string.Empty,
                IdEstatusPuesto = p.IdEstatusPuesto
            }).ToList();

            var empleados = await _context.Empleados.AsNoTracking()
                .Where(e => e.IdEstatusEmpleado)
                .OrderBy(e => e.NombreEmpleado)
                .Select(e => new EmpleadoFirmaOptionDto
                {
                    IdEmpleado = e.IdEmpleado,
                    NombreEmpleado = e.NombreEmpleado.Trim(),
                    Correo = e.Correo
                })
                .ToListAsync();

            var formatosRaw = await _context.FormatosArchivos.AsNoTracking()
                .Where(f => f.IdFormatoArchivo > 0 && f.IdEstatusFormatoArchivo == true)
                .ToListAsync();

            var formatos = formatosRaw
                .GroupBy(f => f.IdFormatoArchivo)
                .OrderBy(g => g.Key)
                .Select(g => new FormatoArchivoSimpleDto
                {
                    IdFormatoArchivo = g.Key,
                    NombreFormatoArchivo = (g.First().NombreFormatoArchivo ?? string.Empty).Trim(),
                    Extensiones = string.Join(", ", g.Select(x => "." + x.Extension.Trim().ToLowerInvariant()).Distinct())
                })
                .ToList();

            var procesos = await _context.Procesos.AsNoTracking()
                .Where(p => p.IdEstatusProceso)
                .OrderBy(p => p.NombreProceso)
                .Select(p => new ProcesoSimpleDto
                {
                    IdProceso = p.IdProceso,
                    ClaveProceso = (p.ClaveProceso ?? string.Empty).Trim(),
                    NombreProceso = (p.NombreProceso ?? string.Empty).Trim(),
                    IdEstatusProceso = p.IdEstatusProceso
                })
                .ToListAsync();

            var tiposMap = tipos.ToDictionary(t => t.IdTipoDocumento, t => t.NombreTipoDocumento);

            var docsVigentesRaw = await _context.Documentos.AsNoTracking()
                .Where(d => d.IdEstatusDocumento == SolicitudConstantes.DocEstatusDistribuido ||
                            d.IdEstatusDocumento == SolicitudConstantes.DocEstatusImplementado)
                .OrderBy(d => d.NombreDocumento)
                .ToListAsync();

            var docsVigentes = docsVigentesRaw.Select(d => new DocumentoVigenteSimpleDto
            {
                IdDocumento = d.IdDocumento,
                NombreDocumento = (d.NombreDocumento ?? string.Empty).Trim(),
                NumeroDocumento = d.NumeroDocumento,
                CodigoManual = d.CodigoManual,
                RevisionDocumento = d.RevisionDocumento ?? 0,
                IdEstatusDocumento = d.IdEstatusDocumento ?? 0,
                EstatusDocumentoNombre = SolicitudConstantes.GetEstatusDocumentoNombre(d.IdEstatusDocumento),
                IdTipoDocumento = d.IdTipoDocumento,
                TipoDocumentoNombre = d.IdTipoDocumento.HasValue && tiposMap.TryGetValue(d.IdTipoDocumento.Value, out var tn) ? tn : null
            }).ToList();

            var revisoresFormaIds = await _context.EmpleadosRoles.AsNoTracking()
                .Where(er => er.IdRol == SolicitudConstantes.RolRevisionForma)
                .Select(er => er.IdEmpleado)
                .Distinct()
                .ToListAsync();

            var revisoresTecnicosIds = await _context.EmpleadosRoles.AsNoTracking()
                .Where(er => er.IdRol == SolicitudConstantes.RolRevisionTecnica)
                .Select(er => er.IdEmpleado)
                .Distinct()
                .ToListAsync();

            return new SolicitudCatalogosDto
            {
                TiposDocumentos = tipos,
                Normativas = normativas,
                Departamentos = departamentos,
                Puestos = puestos,
                Empleados = empleados,
                FormatosArchivos = formatos,
                Procesos = procesos,
                DocumentosVigentes = docsVigentes,
                RevisoresForma = empleados.Where(e => revisoresFormaIds.Contains(e.IdEmpleado)).ToList(),
                RevisoresTecnicos = empleados.Where(e => revisoresTecnicosIds.Contains(e.IdEmpleado)).ToList()
            };
        }

        public async Task<SolicitudResultDto> CreateAsync(CreateSolicitudRequest request, int currentUserId)
        {
            if (currentUserId <= 0)
            {
                return Error("No se pudo identificar al empleado solicitante.");
            }

            if (request.IdTipoSolicitud is not (
                SolicitudConstantes.TipoNuevoDocumento or
                SolicitudConstantes.TipoInactivacion or
                SolicitudConstantes.TipoModificacion or
                SolicitudConstantes.TipoRemision))
            {
                return Error("El tipo de solicitud especificado no es válido.");
            }

            var now = DateTime.UtcNow;
            var nextNumero = await GetNextNumeroSolicitudAsync(now.Year);

            if (request.IdTipoSolicitud == SolicitudConstantes.TipoNuevoDocumento)
            {
                return await CreateNuevoDocumentoAsync(request, currentUserId, nextNumero, now);
            }

            return await CreateSobreDocumentoExistenteAsync(request, currentUserId, nextNumero, now);
        }

        private async Task<SolicitudResultDto> CreateNuevoDocumentoAsync(
            CreateSolicitudRequest request,
            int currentUserId,
            int numeroSolicitud,
            DateTime now)
        {
            var nombreDoc = request.NombreDocumento?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(nombreDoc))
            {
                return Error("El nombre del documento es obligatorio.");
            }

            if (!request.IdTipoDocumento.HasValue || request.IdTipoDocumento.Value <= 0)
            {
                return Error("Debe seleccionar un tipo de documento.");
            }

            var tipoDoc = await _context.TiposDocumentos.AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdTipoDocumento == request.IdTipoDocumento.Value);

            if (tipoDoc == null || tipoDoc.IdEstatusTipoDocumento != true)
            {
                return Error("El tipo de documento seleccionado no existe o está inactivo.");
            }

            if (!request.IdNormativa.HasValue || request.IdNormativa.Value <= 0)
            {
                return Error("Debe seleccionar una normativa.");
            }

            if (!request.IdDepartamento.HasValue || request.IdDepartamento.Value <= 0)
            {
                return Error("Debe seleccionar un departamento.");
            }

            if (!request.IdPuesto.HasValue || request.IdPuesto.Value <= 0)
            {
                return Error("Debe seleccionar el puesto responsable.");
            }

            if (!request.IdEmpleado.HasValue || request.IdEmpleado.Value <= 0)
            {
                return Error("Debe seleccionar el empleado responsable.");
            }

            if (!request.IdFormatoArchivo.HasValue || request.IdFormatoArchivo.Value <= 0)
            {
                return Error("Debe seleccionar el formato de archivo.");
            }

            var codigoManual = request.CodigoManual?.Trim() ?? string.Empty;
            if (tipoDoc.CodigoLibre == true)
            {
                if (string.IsNullOrWhiteSpace(codigoManual))
                {
                    return Error("Este tipo de documento requiere capturar un código manual.");
                }

                var existeCodigoDoc = await _context.Documentos.AsNoTracking()
                    .AnyAsync(d => d.CodigoManual != null && d.CodigoManual.ToLower() == codigoManual.ToLower());

                var existeCodigoSol = await _context.SolicitudesDocumentos.AsNoTracking()
                    .AnyAsync(s => s.IdEstatusSolicitud != SolicitudConstantes.EstatusRechazada &&
                                   s.CodigoManual != null &&
                                   s.CodigoManual.ToLower() == codigoManual.ToLower());

                if (existeCodigoDoc || existeCodigoSol)
                {
                    return Error($"El código manual '{codigoManual}' ya se encuentra registrado en otro documento o solicitud.");
                }
            }

            if (tipoDoc.CodigoDependiente == true && (!request.IdDocReferencia.HasValue || request.IdDocReferencia.Value <= 0))
            {
                return Error("Este tipo de documento requiere seleccionar un documento padre de referencia.");
            }

            var firmasEntrada = request.Firmas ?? new List<SolicitudFirmaInputDto>();
            var elaboradores = firmasEntrada
                .Where(f => f.IdActividadFirma == SolicitudConstantes.ActividadElaboracion && f.IdEmpleado > 0)
                .ToList();
            var autorizadores = firmasEntrada
                .Where(f => f.IdActividadFirma == SolicitudConstantes.ActividadAutorizacion && f.IdEmpleado > 0)
                .ToList();

            if (elaboradores.Count == 0)
            {
                return Error("Debe asignar al menos un participante para la etapa de Elaboración.");
            }

            if (autorizadores.Count == 0)
            {
                return Error("Debe asignar al menos un participante para la etapa de Autorización.");
            }

            var solicitud = new SolicitudDocumento
            {
                NumeroSolicitud = numeroSolicitud,
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdEmpleadoSolicitante = currentUserId,
                IdNormativa = request.IdNormativa,
                IdTipoDocumento = request.IdTipoDocumento,
                IdDepartamento = request.IdDepartamento,
                NombreDocumento = nombreDoc,
                IdPuesto = request.IdPuesto,
                IdEmpleado = request.IdEmpleado,
                Revision = tipoDoc.NumeroRevisionInicial ?? 0,
                Observacion = string.IsNullOrWhiteSpace(request.Observacion) ? null : request.Observacion.Trim(),
                IdFormatoArchivo = request.IdFormatoArchivo,
                FechaAlta = now,
                IdEstatusSolicitud = SolicitudConstantes.EstatusProceso,
                IdProceso = BuildProcesosXml(request.ProcesosIds),
                AplicaExamen = request.AplicaExamen ? 1 : 0,
                CodigoManual = string.IsNullOrWhiteSpace(codigoManual) ? null : codigoManual,
                IdDocReferencia = request.IdDocReferencia ?? 0
            };

            _context.SolicitudesDocumentos.Add(solicitud);
            await _context.SaveChangesAsync();

            // Guardar puestos de distribución
            var puestosUnicos = (request.PuestosDistribucionIds ?? new List<int>())
                .Where(p => p > 0)
                .Distinct()
                .ToList();

            foreach (var idPuesto in puestosUnicos)
            {
                _context.SolicitudesPuestos.Add(new SolicitudPuesto
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    IdPuesto = idPuesto
                });
            }

            // Construir ruta de firmas híbrida (auto-asignación de Revisión Forma y Revisión Técnica)
            var firmasPropuestas = await BuildHybridSignatureRouteAsync(solicitud.IdSolicitud, firmasEntrada, tipoDoc);
            foreach (var firma in firmasPropuestas)
            {
                _context.SolicitudesFirmas.Add(firma);
            }

            await _context.SaveChangesAsync();

            var folio = $"SOL-{now.Year}-{numeroSolicitud:D4}";
            await NotifyAdminsNewRequestAsync(solicitud, folio, nombreDoc);

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud {folio} creada correctamente y enviada al Administrador para su revisión.",
                IdSolicitud = solicitud.IdSolicitud,
                Folio = folio
            };
        }

        private async Task<SolicitudResultDto> CreateSobreDocumentoExistenteAsync(
            CreateSolicitudRequest request,
            int currentUserId,
            int numeroSolicitud,
            DateTime now)
        {
            if (!request.IdDocumento.HasValue || request.IdDocumento.Value <= 0)
            {
                return Error("Debe seleccionar un documento existente.");
            }

            var observacion = request.Observacion?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(observacion))
            {
                return Error("La justificación / observación es obligatoria.");
            }

            var doc = await _context.Documentos
                .FirstOrDefaultAsync(d => d.IdDocumento == request.IdDocumento.Value);

            if (doc == null)
            {
                return Error("El documento seleccionado no existe.");
            }

            if (doc.IdEstatusDocumento is not (SolicitudConstantes.DocEstatusDistribuido or SolicitudConstantes.DocEstatusImplementado))
            {
                return Error("Solo se pueden crear solicitudes sobre documentos vigentes (Distribuido o Implementado).");
            }

            // Bloqueo de doble solicitud activa sobre el mismo documento
            var tieneActiva = await _context.SolicitudesDocumentos.AsNoTracking()
                .AnyAsync(s => s.IdDocumento == doc.IdDocumento &&
                               s.IdEstatusSolicitud == SolicitudConstantes.EstatusProceso);

            if (tieneActiva)
            {
                return Error("Ya existe una solicitud activa (En Proceso) para este documento.");
            }

            var autoAprobarRemision = false;
            if (request.IdTipoSolicitud == SolicitudConstantes.TipoRemision)
            {
                var config = await GetOrCreateConfigEntityAsync();
                autoAprobarRemision = config.AutoAprobarRemision;
            }

            var solicitud = new SolicitudDocumento
            {
                NumeroSolicitud = numeroSolicitud,
                IdTipoSolicitud = request.IdTipoSolicitud,
                IdEmpleadoSolicitante = currentUserId,
                IdDocumento = doc.IdDocumento,
                IdNormativa = doc.IdNormativa,
                IdTipoDocumento = doc.IdTipoDocumento,
                IdDepartamento = doc.IdDepartamento,
                NombreDocumento = doc.NombreDocumento,
                IdPuesto = doc.IdPuesto,
                IdEmpleado = doc.IdEmpleado,
                Revision = doc.RevisionDocumento ?? 0,
                Observacion = observacion,
                IdFormatoArchivo = doc.IdFormatoArchivo,
                FechaAlta = now,
                IdEstatusSolicitud = autoAprobarRemision ? SolicitudConstantes.EstatusAceptada : SolicitudConstantes.EstatusProceso,
                FechaAutorizacion = autoAprobarRemision ? now : null,
                IdEmpleadoAutorizo = autoAprobarRemision ? currentUserId : null,
                IdProceso = doc.IdProceso,
                AplicaExamen = doc.AplicaExamen ?? 0,
                CodigoManual = doc.CodigoManual,
                IdDocReferencia = doc.IdDocReferencia ?? 0
            };

            _context.SolicitudesDocumentos.Add(solicitud);

            if (autoAprobarRemision)
            {
                doc.FechaReemision = new DateTime(now.Year, now.Month, 1);
                doc.FechaActualiza = now;
                doc.IdEmpleadoActualiza = currentUserId;
            }

            await _context.SaveChangesAsync();

            var folio = $"SOL-{now.Year}-{numeroSolicitud:D4}";
            var docNombre = (doc.NombreDocumento ?? $"Documento #{doc.IdDocumento}").Trim();

            if (autoAprobarRemision)
            {
                await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: true, motivoRechazo: null);
                return new SolicitudResultDto
                {
                    Resultado = 1,
                    Mensaje = $"Solicitud de Remisión {folio} aprobada automáticamente y fecha de remisión actualizada.",
                    IdSolicitud = solicitud.IdSolicitud,
                    IdDocumento = doc.IdDocumento,
                    Folio = folio
                };
            }

            await NotifyAdminsNewRequestAsync(solicitud, folio, docNombre);

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud {folio} creada correctamente y enviada al Administrador para su revisión.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = doc.IdDocumento,
                Folio = folio
            };
        }

        public async Task<SolicitudResultDto> ApproveAsync(int idSolicitud, ApproveSolicitudRequest? request, int adminUserId)
        {
            if (adminUserId <= 0)
            {
                return Error("No se pudo identificar al administrador autenticado.");
            }

            var solicitud = await _context.SolicitudesDocumentos
                .FirstOrDefaultAsync(s => s.IdSolicitud == idSolicitud);

            if (solicitud == null)
            {
                return Error($"No se encontró la solicitud con ID {idSolicitud}.");
            }

            if (solicitud.IdEstatusSolicitud != SolicitudConstantes.EstatusProceso)
            {
                return Error("Solo se pueden aprobar solicitudes que se encuentren en estatus 'En Proceso'.");
            }

            var now = DateTime.UtcNow;
            var numSol = solicitud.NumeroSolicitud ?? solicitud.IdSolicitud;
            var folio = $"SOL-{(solicitud.FechaAlta ?? now).Year}-{numSol:D4}";

            switch (solicitud.IdTipoSolicitud)
            {
                case SolicitudConstantes.TipoNuevoDocumento:
                    return await ApproveNuevoDocumentoAsync(solicitud, request, adminUserId, folio, now);

                case SolicitudConstantes.TipoInactivacion:
                    return await ApproveInactivacionAsync(solicitud, adminUserId, folio, now);

                case SolicitudConstantes.TipoModificacion:
                    return await ApproveModificacionAsync(solicitud, request, adminUserId, folio, now);

                case SolicitudConstantes.TipoRemision:
                    return await ApproveRemisionAsync(solicitud, adminUserId, folio, now);

                default:
                    return Error("Tipo de solicitud no soportado para aprobación.");
            }
        }

        private async Task<SolicitudResultDto> ApproveNuevoDocumentoAsync(
            SolicitudDocumento solicitud,
            ApproveSolicitudRequest? request,
            int adminUserId,
            string folio,
            DateTime now)
        {
            var tipoDoc = solicitud.IdTipoDocumento.HasValue
                ? await _context.TiposDocumentos.AsNoTracking().FirstOrDefaultAsync(t => t.IdTipoDocumento == solicitud.IdTipoDocumento.Value)
                : null;

            // Si el administrador ajustó la ruta de firmas antes de aprobar, actualizar Doc_RSolicitudFirma
            if (request?.FirmasAjustadas is { Count: > 0 })
            {
                var validationError = ValidateSignatureList(request.FirmasAjustadas);
                if (validationError != null) return Error(validationError);

                var existentes = await _context.SolicitudesFirmas
                    .Where(sf => sf.IdSolicitud == solicitud.IdSolicitud)
                    .ToListAsync();
                _context.SolicitudesFirmas.RemoveRange(existentes);

                var ordenadas = request.FirmasAjustadas
                    .Where(f => f.IdEmpleado > 0 && f.IdActividadFirma is >= 1 and <= 5)
                    .OrderBy(f => f.IdActividadFirma)
                    .ToList();

                var cuenta = 1;
                foreach (var f in ordenadas)
                {
                    _context.SolicitudesFirmas.Add(new SolicitudFirma
                    {
                        IdSolicitud = solicitud.IdSolicitud,
                        Cuenta = cuenta++,
                        IdActividadFirma = f.IdActividadFirma,
                        IdEmpleado = f.IdEmpleado
                    });
                }

                await _context.SaveChangesAsync();
            }

            var numeroDocumento = await CalculateNextNumeroDocumentoAsync(solicitud, tipoDoc);
            var revisionInicial = tipoDoc?.NumeroRevisionInicial ?? solicitud.Revision ?? 0;

            var documento = new Documento
            {
                IdNormativa = solicitud.IdNormativa,
                IdDepartamento = solicitud.IdDepartamento,
                IdTipoDocumento = solicitud.IdTipoDocumento,
                IdProceso = solicitud.IdProceso ?? "<Procesos/>",
                IdDocReferencia = solicitud.IdDocReferencia ?? 0,
                NumeroDocumento = numeroDocumento,
                NombreDocumento = solicitud.NombreDocumento,
                IdPuesto = solicitud.IdPuesto,
                IdEmpleado = solicitud.IdEmpleado,
                IdEstatusDocumento = SolicitudConstantes.DocEstatusElaboracion,
                RevisionDocumento = revisionInicial,
                IdFormatoArchivo = solicitud.IdFormatoArchivo,
                FechaAltaDocumento = now,
                IdEmpleadoAlta = adminUserId,
                AplicaExamen = solicitud.AplicaExamen ?? 0,
                CodigoManual = solicitud.CodigoManual ?? string.Empty
            };

            _context.Documentos.Add(documento);
            await _context.SaveChangesAsync();

            solicitud.IdDocumento = documento.IdDocumento;
            solicitud.IdEstatusSolicitud = SolicitudConstantes.EstatusAceptada;
            solicitud.FechaAutorizacion = now;
            solicitud.IdEmpleadoAutorizo = adminUserId;

            // Materializar Doc_TFirma desde Doc_RSolicitudFirma
            var propuestas = await _context.SolicitudesFirmas.AsNoTracking()
                .Where(sf => sf.IdSolicitud == solicitud.IdSolicitud)
                .OrderBy(sf => sf.Cuenta ?? sf.IdActividadFirma ?? 0)
                .ThenBy(sf => sf.IdPropuestaFirma)
                .ToListAsync();

            int? primerElaboradorId = null;
            if (propuestas.Count > 0)
            {
                var firstElaboracionMarked = false;
                var cuentaFirma = 1;
                foreach (var p in propuestas)
                {
                    var isFirstElaboracion = !firstElaboracionMarked && p.IdActividadFirma == SolicitudConstantes.ActividadElaboracion;
                    if (isFirstElaboracion)
                    {
                        firstElaboracionMarked = true;
                        primerElaboradorId = p.IdEmpleado;
                    }

                    _context.Firmas.Add(new Firma
                    {
                        IdDocumento = documento.IdDocumento,
                        IdEmpleado = p.IdEmpleado,
                        FechaAsignada = now,
                        IdActividadFirma = p.IdActividadFirma,
                        CuentaFirma = p.Cuenta ?? cuentaFirma,
                        Aceptado = isFirstElaboracion ? 1 : 0
                    });
                    cuentaFirma++;
                }
            }
            else
            {
                primerElaboradorId = solicitud.IdEmpleado ?? solicitud.IdEmpleadoSolicitante ?? adminUserId;
                _context.Firmas.Add(new Firma
                {
                    IdDocumento = documento.IdDocumento,
                    IdEmpleado = primerElaboradorId,
                    FechaAsignada = now,
                    IdActividadFirma = SolicitudConstantes.ActividadElaboracion,
                    CuentaFirma = 1,
                    Aceptado = 1
                });
            }

            await _context.SaveChangesAsync();

            var docNombre = (documento.NombreDocumento ?? $"Documento #{documento.IdDocumento}").Trim();
            await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: true, motivoRechazo: null);
            if (primerElaboradorId.HasValue && primerElaboradorId != solicitud.IdEmpleadoSolicitante)
            {
                await NotifyElaboradorAssignedAsync(primerElaboradorId.Value, folio, docNombre);
            }

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud {folio} aprobada. Se creó el documento #{documento.IdDocumento} en estatus Elaboración.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = documento.IdDocumento,
                Folio = folio
            };
        }

        private async Task<SolicitudResultDto> ApproveInactivacionAsync(
            SolicitudDocumento solicitud,
            int adminUserId,
            string folio,
            DateTime now)
        {
            if (!solicitud.IdDocumento.HasValue)
            {
                return Error("La solicitud de inactivación no tiene un documento asociado.");
            }

            var doc = await _context.Documentos.FirstOrDefaultAsync(d => d.IdDocumento == solicitud.IdDocumento.Value);
            if (doc == null)
            {
                return Error("El documento asociado a la solicitud no existe.");
            }

            // Gobernamos la baja exclusivamente con IdEstatusDocumento = 7 (Baja) respaldando IdEstatusDocumentoAnterior
            doc.IdEstatusDocumentoAnterior = doc.IdEstatusDocumento;
            doc.IdEstatusDocumento = SolicitudConstantes.DocEstatusBaja;
            doc.FechaActualiza = now;
            doc.IdEmpleadoActualiza = adminUserId;

            solicitud.IdEstatusSolicitud = SolicitudConstantes.EstatusAceptada;
            solicitud.FechaAutorizacion = now;
            solicitud.IdEmpleadoAutorizo = adminUserId;

            await _context.SaveChangesAsync();

            var docNombre = (doc.NombreDocumento ?? $"Documento #{doc.IdDocumento}").Trim();
            await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: true, motivoRechazo: null);

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud de inactivación {folio} aprobada. El documento pasó a estatus Baja.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = doc.IdDocumento,
                Folio = folio
            };
        }

        private async Task<SolicitudResultDto> ApproveModificacionAsync(
            SolicitudDocumento solicitud,
            ApproveSolicitudRequest? request,
            int adminUserId,
            string folio,
            DateTime now)
        {
            if (!solicitud.IdDocumento.HasValue)
            {
                return Error("La solicitud de modificación no tiene un documento asociado.");
            }

            var doc = await _context.Documentos.FirstOrDefaultAsync(d => d.IdDocumento == solicitud.IdDocumento.Value);
            if (doc == null)
            {
                return Error("El documento asociado a la solicitud no existe.");
            }

            if (request?.FirmasAjustadas is { Count: > 0 })
            {
                var validationError = ValidateSignatureList(request.FirmasAjustadas);
                if (validationError != null) return Error(validationError);
            }

            // Respaldar firmas actuales en Doc_TFirmaHistorial antes de reiniciar el flujo
            var firmasActuales = await _context.Firmas
                .Where(f => f.IdDocumento == doc.IdDocumento)
                .OrderBy(f => f.CuentaFirma ?? f.IdActividadFirma ?? 0)
                .ToListAsync();

            if (firmasActuales.Count > 0)
            {
                var empleadosMap = await _context.Empleados.AsNoTracking()
                    .ToDictionaryAsync(e => e.IdEmpleado, e => e.NombreEmpleado.Trim());

                var revisionActual = doc.RevisionDocumento ?? 0;
                foreach (var fa in firmasActuales)
                {
                    _context.FirmasHistorial.Add(new FirmaHistorial
                    {
                        IdDocumento = doc.IdDocumento,
                        RevisionDocumento = revisionActual,
                        IdEmpleado = fa.IdEmpleado,
                        NombreEmpleado = fa.IdEmpleado.HasValue && empleadosMap.TryGetValue(fa.IdEmpleado.Value, out var en) ? en : string.Empty,
                        FechaAsignada = fa.FechaAsignada,
                        FirmaCodigo = fa.FirmaCodigo,
                        IdActividadFirma = fa.IdActividadFirma,
                        Aceptado = fa.Aceptado,
                        CuentaFirma = fa.CuentaFirma,
                        FechaFirma = fa.FechaFirma,
                        ComentarioRechazo = fa.ComentarioRechazo
                    });
                }
            }

            // Transicionar documento a Revisión (5) respaldando estatus anterior
            doc.IdEstatusDocumentoAnterior = doc.IdEstatusDocumento;
            doc.IdEstatusDocumento = SolicitudConstantes.DocEstatusRevision;
            doc.FechaRevision = now;
            doc.FechaActualiza = now;
            doc.IdEmpleadoActualiza = adminUserId;

            solicitud.IdEstatusSolicitud = SolicitudConstantes.EstatusAceptada;
            solicitud.FechaAutorizacion = now;
            solicitud.IdEmpleadoAutorizo = adminUserId;

            int? primerElaboradorId = null;
            if (request?.FirmasAjustadas is { Count: > 0 })
            {
                _context.Firmas.RemoveRange(firmasActuales);

                var ordenadas = request.FirmasAjustadas
                    .Where(f => f.IdEmpleado > 0 && f.IdActividadFirma is >= 1 and <= 5)
                    .OrderBy(f => f.IdActividadFirma)
                    .ToList();

                var firstElaboracionMarked = false;
                var cuenta = 1;
                foreach (var f in ordenadas)
                {
                    var isFirstElaboracion = !firstElaboracionMarked && f.IdActividadFirma == SolicitudConstantes.ActividadElaboracion;
                    if (isFirstElaboracion)
                    {
                        firstElaboracionMarked = true;
                        primerElaboradorId = f.IdEmpleado;
                    }

                    _context.Firmas.Add(new Firma
                    {
                        IdDocumento = doc.IdDocumento,
                        IdEmpleado = f.IdEmpleado,
                        FechaAsignada = now,
                        IdActividadFirma = f.IdActividadFirma,
                        CuentaFirma = cuenta++,
                        Aceptado = isFirstElaboracion ? 1 : 0
                    });
                }
            }
            else if (firmasActuales.Count > 0)
            {
                var firstElaboracionMarked = false;
                foreach (var fa in firmasActuales)
                {
                    fa.FirmaCodigo = null;
                    fa.FechaFirma = null;
                    fa.ComentarioRechazo = null;
                    fa.Aceptado = 0;

                    if (!firstElaboracionMarked && fa.IdActividadFirma == SolicitudConstantes.ActividadElaboracion)
                    {
                        firstElaboracionMarked = true;
                        fa.Aceptado = 1;
                        fa.FechaAsignada = now;
                        primerElaboradorId = fa.IdEmpleado;
                    }
                }
            }
            else
            {
                primerElaboradorId = doc.IdEmpleado ?? solicitud.IdEmpleadoSolicitante ?? adminUserId;
                _context.Firmas.Add(new Firma
                {
                    IdDocumento = doc.IdDocumento,
                    IdEmpleado = primerElaboradorId,
                    FechaAsignada = now,
                    IdActividadFirma = SolicitudConstantes.ActividadElaboracion,
                    CuentaFirma = 1,
                    Aceptado = 1
                });
            }

            await _context.SaveChangesAsync();

            var docNombre = (doc.NombreDocumento ?? $"Documento #{doc.IdDocumento}").Trim();
            await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: true, motivoRechazo: null);
            if (primerElaboradorId.HasValue && primerElaboradorId != solicitud.IdEmpleadoSolicitante)
            {
                await NotifyElaboradorAssignedAsync(primerElaboradorId.Value, folio, docNombre);
            }

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud de modificación {folio} aprobada. El documento pasó a estatus Revisión.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = doc.IdDocumento,
                Folio = folio
            };
        }

        private async Task<SolicitudResultDto> ApproveRemisionAsync(
            SolicitudDocumento solicitud,
            int adminUserId,
            string folio,
            DateTime now)
        {
            if (!solicitud.IdDocumento.HasValue)
            {
                return Error("La solicitud de remisión no tiene un documento asociado.");
            }

            var doc = await _context.Documentos.FirstOrDefaultAsync(d => d.IdDocumento == solicitud.IdDocumento.Value);
            if (doc == null)
            {
                return Error("El documento asociado a la solicitud no existe.");
            }

            doc.FechaReemision = new DateTime(now.Year, now.Month, 1);
            doc.FechaActualiza = now;
            doc.IdEmpleadoActualiza = adminUserId;

            solicitud.IdEstatusSolicitud = SolicitudConstantes.EstatusAceptada;
            solicitud.FechaAutorizacion = now;
            solicitud.IdEmpleadoAutorizo = adminUserId;

            await _context.SaveChangesAsync();

            var docNombre = (doc.NombreDocumento ?? $"Documento #{doc.IdDocumento}").Trim();
            await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: true, motivoRechazo: null);

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud de remisión {folio} aprobada y fecha de remisión actualizada.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = doc.IdDocumento,
                Folio = folio
            };
        }

        public async Task<SolicitudResultDto> RejectAsync(int idSolicitud, RejectSolicitudRequest request, int adminUserId)
        {
            if (adminUserId <= 0)
            {
                return Error("No se pudo identificar al administrador autenticado.");
            }

            var motivo = request.MotivoRechazo?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(motivo))
            {
                return Error("El motivo de rechazo es obligatorio.");
            }

            if (motivo.Length > 1000)
            {
                return Error("El motivo de rechazo no puede exceder los 1000 caracteres.");
            }

            var solicitud = await _context.SolicitudesDocumentos
                .FirstOrDefaultAsync(s => s.IdSolicitud == idSolicitud);

            if (solicitud == null)
            {
                return Error($"No se encontró la solicitud con ID {idSolicitud}.");
            }

            if (solicitud.IdEstatusSolicitud != SolicitudConstantes.EstatusProceso)
            {
                return Error("Solo se pueden rechazar solicitudes que se encuentren en estatus 'En Proceso'.");
            }

            var now = DateTime.UtcNow;
            solicitud.IdEstatusSolicitud = SolicitudConstantes.EstatusRechazada;
            solicitud.MotivoRechazo = motivo;
            solicitud.FechaAutorizacion = now;
            solicitud.IdEmpleadoAutorizo = adminUserId;

            await _context.SaveChangesAsync();

            var numSol = solicitud.NumeroSolicitud ?? solicitud.IdSolicitud;
            var folio = $"SOL-{(solicitud.FechaAlta ?? now).Year}-{numSol:D4}";
            var docNombre = !string.IsNullOrWhiteSpace(solicitud.NombreDocumento)
                ? solicitud.NombreDocumento.Trim()
                : $"Solicitud #{solicitud.IdSolicitud}";

            await NotifyRequesterDecisionAsync(solicitud, folio, docNombre, approved: false, motivoRechazo: motivo);

            return new SolicitudResultDto
            {
                Resultado = 1,
                Mensaje = $"Solicitud {folio} rechazada correctamente.",
                IdSolicitud = solicitud.IdSolicitud,
                IdDocumento = solicitud.IdDocumento,
                Folio = folio
            };
        }

        public async Task<ConfiguracionDocumentoDto> GetConfiguracionAsync()
        {
            var config = await GetOrCreateConfigEntityAsync();
            return new ConfiguracionDocumentoDto
            {
                IdConfiguracionDocumento = config.IdConfiguracionDocumento,
                CalificacionAprobatoria = config.CalificacionAprobatoria,
                VigenciaDocumento = config.VigenciaDocumento,
                AutoAprobarRemision = config.AutoAprobarRemision
            };
        }

        public async Task<ConfiguracionDocumentoDto> UpdateConfiguracionAsync(UpdateConfiguracionDocumentoRequest request)
        {
            var config = await GetOrCreateConfigEntityAsync();
            config.AutoAprobarRemision = request.AutoAprobarRemision;
            await _context.SaveChangesAsync();

            return new ConfiguracionDocumentoDto
            {
                IdConfiguracionDocumento = config.IdConfiguracionDocumento,
                CalificacionAprobatoria = config.CalificacionAprobatoria,
                VigenciaDocumento = config.VigenciaDocumento,
                AutoAprobarRemision = config.AutoAprobarRemision
            };
        }

        // ==================== Helpers privados ====================

        private async Task<ConfiguracionDocumento> GetOrCreateConfigEntityAsync()
        {
            var config = await _context.ConfiguracionesDocumentos.FirstOrDefaultAsync();
            if (config == null)
            {
                config = new ConfiguracionDocumento
                {
                    IdConfiguracionDocumento = 1,
                    CalificacionAprobatoria = 80,
                    VigenciaDocumento = 365,
                    AutoAprobarRemision = false
                };
                _context.ConfiguracionesDocumentos.Add(config);
                await _context.SaveChangesAsync();
            }
            return config;
        }

        private async Task<int> GetNextNumeroSolicitudAsync(int year)
        {
            var maxDelAnio = await _context.SolicitudesDocumentos.AsNoTracking()
                .Where(s => s.FechaAlta.HasValue && s.FechaAlta.Value.Year == year)
                .MaxAsync(s => s.NumeroSolicitud) ?? 0;

            return maxDelAnio + 1;
        }

        private async Task<int> CalculateNextNumeroDocumentoAsync(SolicitudDocumento solicitud, TipoDocumento? tipoDoc)
        {
            var query = _context.Documentos.AsNoTracking()
                .Where(d => d.IdTipoDocumento == solicitud.IdTipoDocumento);

            if (tipoDoc?.CodigoDependiente == true && tipoDoc.CodigoLibre != true)
            {
                var refId = solicitud.IdDocReferencia ?? 0;
                query = query.Where(d => (d.IdDocReferencia ?? 0) == refId);
            }
            else if (tipoDoc?.CodigoLibre != true)
            {
                query = query.Where(d => d.IdDepartamento == solicitud.IdDepartamento);
            }

            var maxNum = await query.MaxAsync(d => d.NumeroDocumento) ?? 0;

            return maxNum + 1;
        }

        private async Task<List<SolicitudFirma>> BuildHybridSignatureRouteAsync(
            int idSolicitud,
            List<SolicitudFirmaInputDto> requestFirmas,
            TipoDocumento tipoDoc)
        {
            var resultado = new List<(int Actividad, int IdEmpleado)>();

            // 1. Elaboración (del solicitante)
            foreach (var f in requestFirmas.Where(x => x.IdActividadFirma == SolicitudConstantes.ActividadElaboracion && x.IdEmpleado > 0))
            {
                resultado.Add((SolicitudConstantes.ActividadElaboracion, f.IdEmpleado));
            }

            // 2. Revisión Forma (auto-asignada por rol 10 si no fue enviada explícitamente)
            var revForma = requestFirmas.Where(x => x.IdActividadFirma == SolicitudConstantes.ActividadRevisionForma && x.IdEmpleado > 0).ToList();
            if (revForma.Count > 0)
            {
                foreach (var f in revForma) resultado.Add((SolicitudConstantes.ActividadRevisionForma, f.IdEmpleado));
            }
            else
            {
                var autoForma = await GetFirstActiveEmployeeByRoleAsync(SolicitudConstantes.RolRevisionForma);
                if (autoForma.HasValue)
                {
                    resultado.Add((SolicitudConstantes.ActividadRevisionForma, autoForma.Value));
                }
            }

            // 3. Revisión Técnica (solo si TipoDocumento.IdRevisionTecnica > 0)
            var requiereRevTecnica = (tipoDoc.IdRevisionTecnica ?? 0) > 0;
            if (requiereRevTecnica)
            {
                var revTecnica = requestFirmas.Where(x => x.IdActividadFirma == SolicitudConstantes.ActividadRevisionTecnica && x.IdEmpleado > 0).ToList();
                if (revTecnica.Count > 0)
                {
                    foreach (var f in revTecnica) resultado.Add((SolicitudConstantes.ActividadRevisionTecnica, f.IdEmpleado));
                }
                else
                {
                    var autoTecnica = await GetFirstActiveEmployeeByRoleAsync(SolicitudConstantes.RolRevisionTecnica);
                    if (autoTecnica.HasValue)
                    {
                        resultado.Add((SolicitudConstantes.ActividadRevisionTecnica, autoTecnica.Value));
                    }
                }
            }

            // 4. Revisión (del solicitante, opcional)
            foreach (var f in requestFirmas.Where(x => x.IdActividadFirma == SolicitudConstantes.ActividadRevision && x.IdEmpleado > 0))
            {
                resultado.Add((SolicitudConstantes.ActividadRevision, f.IdEmpleado));
            }

            // 5. Autorización (del solicitante, obligatorio)
            foreach (var f in requestFirmas.Where(x => x.IdActividadFirma == SolicitudConstantes.ActividadAutorizacion && x.IdEmpleado > 0))
            {
                resultado.Add((SolicitudConstantes.ActividadAutorizacion, f.IdEmpleado));
            }

            var cuenta = 1;
            return resultado
                .OrderBy(r => r.Actividad)
                .Select(r => new SolicitudFirma
                {
                    IdSolicitud = idSolicitud,
                    Cuenta = cuenta++,
                    IdActividadFirma = r.Actividad,
                    IdEmpleado = r.IdEmpleado
                })
                .ToList();
        }

        private async Task<int?> GetFirstActiveEmployeeByRoleAsync(int idRol)
        {
            var idsConRol = await _context.EmpleadosRoles.AsNoTracking()
                .Where(er => er.IdRol == idRol)
                .Select(er => er.IdEmpleado)
                .ToListAsync();

            if (idsConRol.Count == 0) return null;

            return await _context.Empleados.AsNoTracking()
                .Where(e => e.IdEstatusEmpleado && idsConRol.Contains(e.IdEmpleado))
                .OrderBy(e => e.IdEmpleado)
                .Select(e => (int?)e.IdEmpleado)
                .FirstOrDefaultAsync();
        }

        private static string? ValidateSignatureList(List<SolicitudFirmaInputDto> firmas)
        {
            var validas = firmas.Where(f => f.IdEmpleado > 0 && f.IdActividadFirma is >= 1 and <= 5).ToList();
            if (!validas.Any(f => f.IdActividadFirma == SolicitudConstantes.ActividadElaboracion))
            {
                return "La ruta de firmas debe incluir al menos un participante en Elaboración.";
            }
            if (!validas.Any(f => f.IdActividadFirma == SolicitudConstantes.ActividadAutorizacion))
            {
                return "La ruta de firmas debe incluir al menos un participante en Autorización.";
            }
            return null;
        }

        private static string BuildProcesosXml(List<int>? procesosIds)
        {
            var unicos = (procesosIds ?? new List<int>()).Where(id => id > 0).Distinct().ToList();
            if (unicos.Count == 0)
            {
                return "<Procesos/>";
            }

            var sb = new StringBuilder("<Procesos>");
            foreach (var id in unicos)
            {
                sb.Append($"<Table1><IdProceso>{id}</IdProceso></Table1>");
            }
            sb.Append("</Procesos>");
            return sb.ToString();
        }

        private static List<int> ParseProcesosXml(string? xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) return new List<int>();
            try
            {
                var doc = XDocument.Parse(xml);
                return doc.Descendants("IdProceso")
                    .Select(el => int.TryParse(el.Value, out var id) ? id : 0)
                    .Where(id => id > 0)
                    .Distinct()
                    .ToList();
            }
            catch
            {
                return new List<int>();
            }
        }

        private async Task NotifyAdminsNewRequestAsync(SolicitudDocumento solicitud, string folio, string docNombre)
        {
            if (_emailService == null) return;

            try
            {
                var adminIds = await _context.EmpleadosRoles.AsNoTracking()
                    .Where(er => er.IdRol == SolicitudConstantes.RolPoderDocumentalAdmin)
                    .Select(er => er.IdEmpleado)
                    .Distinct()
                    .ToListAsync();

                var adminEmails = await _context.Empleados.AsNoTracking()
                    .Where(e => e.IdEstatusEmpleado && adminIds.Contains(e.IdEmpleado) && !string.IsNullOrWhiteSpace(e.Correo))
                    .Select(e => e.Correo!)
                    .Distinct()
                    .ToListAsync();

                if (adminEmails.Count == 0) return;

                var tipoNombre = SolicitudConstantes.GetTipoSolicitudNombre(solicitud.IdTipoSolicitud);
                var html = $@"
                    <div style=""font-family: Inter, Arial, sans-serif; color: #1e2328; max-width: 560px;"">
                      <h2 style=""color: #199ed4;"">Nueva Solicitud de Documento — {WebUtility.HtmlEncode(folio)}</h2>
                      <p>Se ha registrado una nueva solicitud de <strong>{WebUtility.HtmlEncode(tipoNombre)}</strong> pendiente de atención.</p>
                      <ul>
                        <li><strong>Folio:</strong> {WebUtility.HtmlEncode(folio)}</li>
                        <li><strong>Documento:</strong> {WebUtility.HtmlEncode(docNombre)}</li>
                        <li><strong>Observación:</strong> {WebUtility.HtmlEncode(solicitud.Observacion ?? "Sin observaciones")}</li>
                      </ul>
                      <p>Ingresa a la bandeja de <strong>Solicitudes por Atender (Admin)</strong> en iCalidad para revisarla.</p>
                    </div>";

                foreach (var email in adminEmails)
                {
                    await _emailService.SendEmailAsync(email, $"iCalidad - Nueva Solicitud {folio} ({tipoNombre})", html);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "No se pudo enviar correo de nueva solicitud {Folio}", folio);
            }
        }

        private async Task NotifyRequesterDecisionAsync(
            SolicitudDocumento solicitud,
            string folio,
            string docNombre,
            bool approved,
            string? motivoRechazo)
        {
            if (_emailService == null || !solicitud.IdEmpleadoSolicitante.HasValue) return;

            try
            {
                var solicitante = await _context.Empleados.AsNoTracking()
                    .FirstOrDefaultAsync(e => e.IdEmpleado == solicitud.IdEmpleadoSolicitante.Value);

                if (solicitante == null || string.IsNullOrWhiteSpace(solicitante.Correo)) return;

                var estadoTexto = approved ? "Aprobada" : "Rechazada";
                var color = approved ? "#16a34a" : "#dc2626";
                var tipoNombre = SolicitudConstantes.GetTipoSolicitudNombre(solicitud.IdTipoSolicitud);
                var motivoHtml = !approved && !string.IsNullOrWhiteSpace(motivoRechazo)
                    ? $"<p><strong>Motivo de rechazo:</strong> {WebUtility.HtmlEncode(motivoRechazo)}</p>"
                    : string.Empty;

                var html = $@"
                    <div style=""font-family: Inter, Arial, sans-serif; color: #1e2328; max-width: 560px;"">
                      <h2 style=""color: {color};"">Solicitud {estadoTexto} — {WebUtility.HtmlEncode(folio)}</h2>
                      <p>Hola <strong>{WebUtility.HtmlEncode(solicitante.NombreEmpleado)}</strong>,</p>
                      <p>Tu solicitud de <strong>{WebUtility.HtmlEncode(tipoNombre)}</strong> para el documento <strong>{WebUtility.HtmlEncode(docNombre)}</strong> ha sido <strong>{estadoTexto}</strong>.</p>
                      {motivoHtml}
                    </div>";

                await _emailService.SendEmailAsync(
                    solicitante.Correo,
                    $"iCalidad - Solicitud {folio} {estadoTexto}",
                    html);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "No se pudo enviar correo de decisión de solicitud {Folio}", folio);
            }
        }

        private async Task NotifyElaboradorAssignedAsync(int idEmpleadoElaborador, string folio, string docNombre)
        {
            if (_emailService == null) return;

            try
            {
                var elaborador = await _context.Empleados.AsNoTracking()
                    .FirstOrDefaultAsync(e => e.IdEmpleado == idEmpleadoElaborador);

                if (elaborador == null || string.IsNullOrWhiteSpace(elaborador.Correo)) return;

                var html = $@"
                    <div style=""font-family: Inter, Arial, sans-serif; color: #1e2328; max-width: 560px;"">
                      <h2 style=""color: #199ed4;"">Documento Asignado para Elaboración — {WebUtility.HtmlEncode(folio)}</h2>
                      <p>Hola <strong>{WebUtility.HtmlEncode(elaborador.NombreEmpleado)}</strong>,</p>
                      <p>Se te ha asignado la etapa de <strong>Elaboración</strong> del documento <strong>{WebUtility.HtmlEncode(docNombre)}</strong>.</p>
                      <p>Ingresa a iCalidad para iniciar la elaboración y flujo de firmas.</p>
                    </div>";

                await _emailService.SendEmailAsync(
                    elaborador.Correo,
                    $"iCalidad - Documento asignado ({folio})",
                    html);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "No se pudo enviar correo al elaborador {IdEmpleado} para {Folio}", idEmpleadoElaborador, folio);
            }
        }

        private static SolicitudResultDto Error(string mensaje) => new()
        {
            Resultado = -1,
            Mensaje = mensaje
        };
    }
}
