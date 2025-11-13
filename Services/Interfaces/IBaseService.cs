
using RealTimeCollaborativeApp.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Services.Interfaces;

public interface IBaseService<TListDto, TDetailDto, TCreateDto, TUpdateDto> 
{
    Task<TDetailDto?> GetByIdAsync(object id);
    Task<IEnumerable<TListDto>> GetAllAsync();
    Task AddAsync(TCreateDto entity);
    Task UpdateAsync(object id, TUpdateDto dto);
    Task<bool> DeleteAsync(object id);

    Guid GetCurrentUserId();
    PaginationDto GetPagingQuery();
}
