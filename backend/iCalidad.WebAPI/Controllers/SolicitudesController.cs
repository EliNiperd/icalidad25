using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.DTOs;

namespace iCalidad.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/documentos/solicitudes")]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _solicitudService;

        public SolicitudesController(ISolicitudService solicitudService)
        {
            _solicitudService = solicitudService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value
                ?? User.FindFirst("id")?.Value
                ?? User.FindFirst("IdEmpleado")?.Value;

            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        [HttpGet("mis")]
        public async Task<IActionResult> GetMisSolicitudes(
            [FromQuery] string? query = null,
            [FromQuery] int? idTipoSolicitud = null,
            [FromQuery] int? idEstatusSolicitud = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "FechaAlta",
            [FromQuery] string? sortOrder = "DESC")
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalUsuario))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo usuarios con rol Poder Documental Usuario pueden consultar Mis Solicitudes."
                });
            }

            var result = await _solicitudService.GetMisSolicitudesAsync(
                userId, query, idTipoSolicitud, idEstatusSolicitud, pageNumber, pageSize, sortBy, sortOrder);

            return Ok(result);
        }

        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminSolicitudes(
            [FromQuery] string? query = null,
            [FromQuery] int? idTipoSolicitud = null,
            [FromQuery] int? idEstatusSolicitud = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "FechaAlta",
            [FromQuery] string? sortOrder = "DESC")
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo el Administrador de Poder Documental puede acceder a esta bandeja."
                });
            }

            var result = await _solicitudService.GetAdminSolicitudesAsync(
                query, idTipoSolicitud, idEstatusSolicitud, pageNumber, pageSize, sortBy, sortOrder);

            return Ok(result);
        }

        [HttpGet("catalogos")]
        public async Task<IActionResult> GetCatalogos()
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            var isUsuario = await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalUsuario);
            var isAdmin = await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin);

            if (!isUsuario && !isAdmin)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "No tienes permisos en el módulo de Poder Documental."
                });
            }

            var result = await _solicitudService.GetCatalogosCreacionAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            var isAdmin = await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin);
            var isUsuario = await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalUsuario);

            if (!isAdmin && !isUsuario)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "No tienes permisos para consultar solicitudes."
                });
            }

            var detail = await _solicitudService.GetByIdAsync(id, userId, isAdmin);
            if (detail == null)
            {
                return NotFound(new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = $"No se encontró la solicitud con ID {id}."
                });
            }

            return Ok(detail);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSolicitudRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalUsuario))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo usuarios con rol Poder Documental Usuario pueden crear solicitudes."
                });
            }

            var result = await _solicitudService.CreateAsync(request, userId);
            if (result.Resultado < 0)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("{id:int}/aprobar")]
        public async Task<IActionResult> Approve(int id, [FromBody] ApproveSolicitudRequest? request = null)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo el Administrador de Poder Documental puede aprobar solicitudes."
                });
            }

            var result = await _solicitudService.ApproveAsync(id, request, userId);
            if (result.Resultado < 0)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("{id:int}/rechazar")]
        public async Task<IActionResult> Reject(int id, [FromBody] RejectSolicitudRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo el Administrador de Poder Documental puede rechazar solicitudes."
                });
            }

            var result = await _solicitudService.RejectAsync(id, request, userId);
            if (result.Resultado < 0)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("configuracion")]
        public async Task<IActionResult> GetConfiguracion()
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo el Administrador de Poder Documental puede consultar la configuración."
                });
            }

            var result = await _solicitudService.GetConfiguracionAsync();
            return Ok(result);
        }

        [HttpPut("configuracion")]
        public async Task<IActionResult> UpdateConfiguracion([FromBody] UpdateConfiguracionDocumentoRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            if (!await _solicitudService.HasRoleAsync(userId, SolicitudConstantes.RolPoderDocumentalAdmin))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new SolicitudResultDto
                {
                    Resultado = -1,
                    Mensaje = "Solo el Administrador de Poder Documental puede modificar la configuración."
                });
            }

            var result = await _solicitudService.UpdateConfiguracionAsync(request);
            return Ok(result);
        }
    }
}
