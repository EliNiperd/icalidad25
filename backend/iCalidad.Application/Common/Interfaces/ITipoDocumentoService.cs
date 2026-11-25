using iCalidad.Application.DTOs;

namespace iCalidad.Application.Common.Interfaces
{
    public interface ITipoDocumentoService
    {
        Task<PagedResult<TipoDocumentoDto>> GetPagedAsync(
            string? searchQuery,
            int pageNumber,
            int pageSize,
            string? sortBy,
            string? sortOrder);

        Task<List<TipoDocumentoSimpleDto>> GetActiveListAsync();

        Task<TipoDocumentoDto?> GetByIdAsync(int id);

        Task<TipoDocumentoResultDto> CreateAsync(CreateTipoDocumentoRequest request, int currentUserId);

        Task<TipoDocumentoResultDto> UpdateAsync(int id, UpdateTipoDocumentoRequest request, int currentUserId);

        Task<TipoDocumentoResultDto> DeleteAsync(int id);
    }
}
