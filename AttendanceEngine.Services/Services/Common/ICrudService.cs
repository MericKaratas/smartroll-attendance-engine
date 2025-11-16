namespace AttendanceEngine.Services.Services.Common;

public interface ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto>
{
    Task<ServiceResult<IEnumerable<TReadDto>>> GetAllAsync();
    Task<ServiceResult<TReadDto>> GetByIdAsync(TKey id);
    Task<ServiceResult<TReadDto>> CreateAsync(TCreateDto dto);
    Task<ServiceResult<bool>> UpdateAsync(TKey id, TUpdateDto dto);
    Task<ServiceResult<bool>> DeleteAsync(TKey id);
}