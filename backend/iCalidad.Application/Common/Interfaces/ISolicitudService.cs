using iCalidad.Application.DTOs;

namespace iCalidad.Application.Common.Interfaces
{
    public interface ISolicitudService
    {
        Task<bool> HasRoleAsync(int idEmpleado, int idRol);

        Task<PagedResult<SolicitudListItemDto>> GetMisSolicitudesAsync(
            int idEmpleadoSolicitante,
            string? query = null,
            int? idTipoSolicitud = null,
            int? idEstatusSolicitud = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = "FechaAlta",
            string? sortOrder = "DESC");

        Task<PagedResult<SolicitudListItemDto>> GetAdminSolicitudesAsync(
            string? query = null,
            int? idTipoSolicitud = null,
            int? idEstatusSolicitud = null,
            int pageNumber = 1,
            int pageSize = 10,
            string? sortBy = "FechaAlta",
            string? sortOrder = "DESC");

        Task<SolicitudDetailDto?> GetByIdAsync(int idSolicitud, int currentUserId, bool isAdmin);

        Task<SolicitudCatalogosDto> GetCatalogosCreacionAsync();

        Task<SolicitudResultDto> CreateAsync(CreateSolicitudRequest request, int currentUserId);

        Task<SolicitudResultDto> ApproveAsync(int idSolicitud, ApproveSolicitudRequest? request, int adminUserId);

        Task<SolicitudResultDto> RejectAsync(int idSolicitud, RejectSolicitudRequest request, int adminUserId);

        Task<ConfiguracionDocumentoDto> GetConfiguracionAsync();

        Task<ConfiguracionDocumentoDto> UpdateConfiguracionAsync(UpdateConfiguracionDocumentoRequest request);
    }
}
