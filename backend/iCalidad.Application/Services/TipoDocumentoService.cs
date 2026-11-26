using Microsoft.EntityFrameworkCore;
using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.DTOs;
using iCalidad.Domain.Entities;

namespace iCalidad.Application.Services
{
    public class TipoDocumentoService : ITipoDocumentoService
    {
        private readonly IApplicationDbContext _context;

        public TipoDocumentoService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<TipoDocumentoDto>> GetPagedAsync(
            string? searchQuery,
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

            var query = _context.TiposDocumentos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var search = searchQuery.Trim().ToUpper();
                var searchIsActivo = "ACTIVO".Contains(search);
                var searchIsInactivo = "INACTIVO".Contains(search);

                query = query.Where(t =>
                    (t.ClaveTipoDocumento != null && t.ClaveTipoDocumento.ToUpper().Contains(search)) ||
                    (t.NombreTipoDocumento != null && t.NombreTipoDocumento.ToUpper().Contains(search)) ||
                    (searchIsActivo && t.IdEstatusTipoDocumento == true) ||
                    (searchIsInactivo && t.IdEstatusTipoDocumento != true));
            }

            var totalRecords = await query.CountAsync();

            var isDescending = string.Equals(sortOrder, "DESC", StringComparison.OrdinalIgnoreCase);
            var sortField = sortBy?.Trim() ?? "NombreTipoDocumento";

            query = sortField.ToLower() switch
            {
                "clavetipodocumento" => isDescending ? query.OrderByDescending(t => t.ClaveTipoDocumento) : query.OrderBy(t => t.ClaveTipoDocumento),
                "idestatustipodocumento" => isDescending ? query.OrderByDescending(t => t.IdEstatusTipoDocumento) : query.OrderBy(t => t.IdEstatusTipoDocumento),
                "tiemporevisionlimite" => isDescending ? query.OrderByDescending(t => t.TiempoRevisionLimite) : query.OrderBy(t => t.TiempoRevisionLimite),
                _ => isDescending ? query.OrderByDescending(t => t.NombreTipoDocumento) : query.OrderBy(t => t.NombreTipoDocumento)
            };

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = items.Select(MapToDto).ToList();

            return new PagedResult<TipoDocumentoDto>
            {
                Items = dtos,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<TipoDocumentoSimpleDto>> GetActiveListAsync()
        {
            var items = await _context.TiposDocumentos
                .Where(t => t.IdEstatusTipoDocumento == true)
                .OrderBy(t => t.NombreTipoDocumento)
                .ToListAsync();

            return items.Select(t => new TipoDocumentoSimpleDto
            {
                IdTipoDocumento = t.IdTipoDocumento,
                ClaveTipoDocumento = (t.ClaveTipoDocumento ?? string.Empty).Trim(),
                NombreTipoDocumento = (t.NombreTipoDocumento ?? string.Empty).Trim(),
                IdEstatusTipoDocumento = t.IdEstatusTipoDocumento ?? true
            }).ToList();
        }

        public async Task<TipoDocumentoDto?> GetByIdAsync(int id)
        {
            var entity = await _context.TiposDocumentos
                .FirstOrDefaultAsync(t => t.IdTipoDocumento == id);

            return entity == null ? null : MapToDto(entity);
        }

        public async Task<TipoDocumentoResultDto> CreateAsync(CreateTipoDocumentoRequest request, int currentUserId)
        {
            var clave = request.ClaveTipoDocumento?.Trim() ?? string.Empty;
            var nombre = request.NombreTipoDocumento?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(nombre))
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "La clave y el nombre del tipo de documento son obligatorios."
                };
            }

            if (request.TiempoRevisionLimite < 1)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El tiempo límite de revisión debe ser al menos 1 día."
                };
            }

            if (request.NumeroRevisionInicial < 0)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El número de revisión inicial debe ser mayor o igual a 0."
                };
            }

            if (request.IdRevisionTecnica.HasValue && request.IdRevisionTecnica.Value < 1)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El ID de revisión técnica debe ser mayor o igual a 1."
                };
            }

            var existeClave = await _context.TiposDocumentos
                .AnyAsync(t => t.ClaveTipoDocumento != null && t.ClaveTipoDocumento.ToUpper() == clave.ToUpper());

            if (existeClave)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"Ya existe un tipo de documento con la clave '{clave}'."
                };
            }

            var existeNombre = await _context.TiposDocumentos
                .AnyAsync(t => t.NombreTipoDocumento != null && t.NombreTipoDocumento.ToUpper() == nombre.ToUpper());

            if (existeNombre)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"Ya existe un tipo de documento con el nombre '{nombre}'."
                };
            }

            var entity = new TipoDocumento
            {
                ClaveTipoDocumento = clave,
                NombreTipoDocumento = nombre,
                IdEstatusTipoDocumento = request.IdEstatusTipoDocumento,
                CodigoLibre = request.CodigoLibre,
                CodigoDependiente = request.CodigoDependiente,
                CodigoPadre = request.CodigoPadre,
                NumeroRevisionInicial = request.NumeroRevisionInicial,
                TiempoRevisionLimite = request.TiempoRevisionLimite,
                Imprimir = request.Imprimir,
                GuardarComo = request.GuardarComo,
                IdRevisionTecnica = request.IdRevisionTecnica,
                Registro = request.Registro,
                DocumentoExterno = request.DocumentoExterno,
                DocumentoEsp = request.DocumentoEsp,
                Proceso = request.Proceso,
                IdEmpleadoAlta = currentUserId,
                FechaAlta = DateTime.UtcNow
            };

            _context.TiposDocumentos.Add(entity);
            await _context.SaveChangesAsync();

            return new TipoDocumentoResultDto
            {
                Resultado = 1,
                Mensaje = "Tipo de documento creado correctamente.",
                IdTipoDocumento = entity.IdTipoDocumento
            };
        }

        public async Task<TipoDocumentoResultDto> UpdateAsync(int id, UpdateTipoDocumentoRequest request, int currentUserId)
        {
            var entity = await _context.TiposDocumentos
                .FirstOrDefaultAsync(t => t.IdTipoDocumento == id);

            if (entity == null)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"No se encontró el tipo de documento con ID {id}."
                };
            }

            var clave = request.ClaveTipoDocumento?.Trim() ?? string.Empty;
            var nombre = request.NombreTipoDocumento?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(nombre))
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "La clave y el nombre del tipo de documento son obligatorios."
                };
            }

            if (request.TiempoRevisionLimite < 1)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El tiempo límite de revisión debe ser al menos 1 día."
                };
            }

            if (request.NumeroRevisionInicial < 0)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El número de revisión inicial debe ser mayor o igual a 0."
                };
            }

            if (request.IdRevisionTecnica.HasValue && request.IdRevisionTecnica.Value < 1)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "El ID de revisión técnica debe ser mayor o igual a 1."
                };
            }

            var existeClave = await _context.TiposDocumentos
                .AnyAsync(t => t.IdTipoDocumento != id && t.ClaveTipoDocumento != null && t.ClaveTipoDocumento.ToUpper() == clave.ToUpper());

            if (existeClave)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"Ya existe otro tipo de documento con la clave '{clave}'."
                };
            }

            var existeNombre = await _context.TiposDocumentos
                .AnyAsync(t => t.IdTipoDocumento != id && t.NombreTipoDocumento != null && t.NombreTipoDocumento.ToUpper() == nombre.ToUpper());

            if (existeNombre)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"Ya existe otro tipo de documento con el nombre '{nombre}'."
                };
            }

            entity.ClaveTipoDocumento = clave;
            entity.NombreTipoDocumento = nombre;
            entity.IdEstatusTipoDocumento = request.IdEstatusTipoDocumento;
            entity.CodigoLibre = request.CodigoLibre;
            entity.CodigoDependiente = request.CodigoDependiente;
            entity.CodigoPadre = request.CodigoPadre;
            entity.NumeroRevisionInicial = request.NumeroRevisionInicial;
            entity.TiempoRevisionLimite = request.TiempoRevisionLimite > 0 ? request.TiempoRevisionLimite : 365;
            entity.Imprimir = request.Imprimir;
            entity.GuardarComo = request.GuardarComo;
            entity.IdRevisionTecnica = request.IdRevisionTecnica;
            entity.Registro = request.Registro;
            entity.DocumentoExterno = request.DocumentoExterno;
            entity.DocumentoEsp = request.DocumentoEsp;
            entity.Proceso = request.Proceso;
            entity.IdEmpleadoActualiza = currentUserId;
            entity.FechaActualiza = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new TipoDocumentoResultDto
            {
                Resultado = 1,
                Mensaje = "Tipo de documento actualizado correctamente.",
                IdTipoDocumento = entity.IdTipoDocumento
            };
        }

        public async Task<TipoDocumentoResultDto> DeleteAsync(int id)
        {
            var entity = await _context.TiposDocumentos
                .FirstOrDefaultAsync(t => t.IdTipoDocumento == id);

            if (entity == null)
            {
                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = $"No se encontró el tipo de documento con ID {id}."
                };
            }

            // TODO (PD-2/PD-3): Validar dependencias en Doc_TDocumento y Doc_TSolicitud cuando se agreguen al DbContext.
            try
            {
                _context.TiposDocumentos.Remove(entity);
                await _context.SaveChangesAsync();

                return new TipoDocumentoResultDto
                {
                    Resultado = 1,
                    Mensaje = "Tipo de documento eliminado correctamente."
                };
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                if (innerMessage.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase) ||
                    innerMessage.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
                {
                    return new TipoDocumentoResultDto
                    {
                        Resultado = -1,
                        Mensaje = "No se puede eliminar el tipo de documento porque tiene documentos o solicitudes asociadas."
                    };
                }

                return new TipoDocumentoResultDto
                {
                    Resultado = -1,
                    Mensaje = "No se pudo eliminar el tipo de documento debido a un error en la base de datos."
                };
            }
        }

        private static TipoDocumentoDto MapToDto(TipoDocumento t) => new()
        {
            IdTipoDocumento = t.IdTipoDocumento,
            ClaveTipoDocumento = (t.ClaveTipoDocumento ?? string.Empty).Trim(),
            NombreTipoDocumento = (t.NombreTipoDocumento ?? string.Empty).Trim(),
            Registro = t.Registro ?? false,
            DocumentoExterno = t.DocumentoExterno ?? false,
            DocumentoEsp = t.DocumentoEsp ?? false,
            IdEstatusTipoDocumento = t.IdEstatusTipoDocumento ?? true,
            Imprimir = t.Imprimir ?? false,
            GuardarComo = t.GuardarComo ?? false,
            CodigoLibre = t.CodigoLibre ?? false,
            CodigoDependiente = t.CodigoDependiente ?? false,
            CodigoPadre = t.CodigoPadre ?? false,
            TiempoRevisionLimite = t.TiempoRevisionLimite ?? 365,
            Proceso = t.Proceso ?? true,
            NumeroRevisionInicial = t.NumeroRevisionInicial ?? 0,
            IdRevisionTecnica = t.IdRevisionTecnica,
            FechaAlta = t.FechaAlta,
            FechaActualiza = t.FechaActualiza
        };
    }
}
