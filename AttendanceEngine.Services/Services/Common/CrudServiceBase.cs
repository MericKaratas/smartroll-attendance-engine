using AttendanceEngine.DataService.Data;

namespace AttendanceEngine.Services.Services.Common;

public class CrudServiceBase<TKey, TEntity, TCreateDto, TUpdateDto, TReadDto>(
    IUnitOfWork unitOfWork,
    IRepository<TKey, TEntity> repository,
    Func<TCreateDto, Task<TEntity>> mapCreateToEntity,
    Func<TUpdateDto, TEntity, Task<TEntity>> mapUpdateToEntity,
    Func<TEntity, Task<TReadDto>> mapEntityToRead
) : ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto>
    where TEntity : class
{
    private const string NotFoundMessage = "Entity not found.";
    private const string CreateFailedMessage = "Failed to create entity.";
    private const string UpdateFailedMessage = "Failed to update entity.";
    private const string DeleteFailedMessage = "Failed to delete entity.";
    private const string RetrieveFailedMessage = "Failed to retrieve entity.";

    public virtual async Task<ServiceResult<IEnumerable<TReadDto>>> GetAllAsync()
    {
        try
        {
            var entities = await repository.All();
            var tasks = entities.Select(mapEntityToRead).ToList(); // Force evaluation
            var dtoList = await Task.WhenAll(tasks);
            return ServiceResult<IEnumerable<TReadDto>>.Ok(dtoList);
        }
        catch (Exception)
        {
            return ServiceResult<IEnumerable<TReadDto>>.Internal(RetrieveFailedMessage);
        }
    }

    public virtual async Task<ServiceResult<TReadDto>> GetByIdAsync(TKey id)
    {
        try
        {
            var entity = await repository.GetByKey(id);
            if (entity is null)
                return ServiceResult<TReadDto>.NotFound(NotFoundMessage);

            var dto = await mapEntityToRead(entity);
            return ServiceResult<TReadDto>.Ok(dto);
        }
        catch (Exception)
        {
            return ServiceResult<TReadDto>.Internal(RetrieveFailedMessage);
        }
    }

    public virtual async Task<ServiceResult<TReadDto>> CreateAsync(TCreateDto dto)
    {
        try
        {
            var entity = await mapCreateToEntity(dto);

            await repository.Add(entity);
            var success = await unitOfWork.CommitAsync();
            if (!success)
                return ServiceResult<TReadDto>.Internal(CreateFailedMessage);

            var readDto = await mapEntityToRead(entity);
            return ServiceResult<TReadDto>.Created(readDto);
        }
        catch (Exception)
        {
            return ServiceResult<TReadDto>.Internal(CreateFailedMessage);
        }
    }


    public virtual async Task<ServiceResult<bool>> UpdateAsync(TKey id, TUpdateDto dto)
    {
        try
        {
            var entity = await repository.GetByKey(id);
            if (entity is null)
                return ServiceResult<bool>.NotFound(NotFoundMessage);

            var updatedEntity = await mapUpdateToEntity(dto, entity);

            await repository.Update(updatedEntity);
            var success = await unitOfWork.CommitAsync();
            return success
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Internal(UpdateFailedMessage);
        }
        catch (Exception)
        {
            return ServiceResult<bool>.Internal(UpdateFailedMessage);
        }
    }

    public virtual async Task<ServiceResult<bool>> DeleteAsync(TKey id)
    {
        try
        {
            var exists = await repository.IsExist(id);
            if (!exists)
                return ServiceResult<bool>.NotFound(NotFoundMessage);

            await repository.Delete(id);
            var success = await unitOfWork.CommitAsync();
            return success
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Internal(DeleteFailedMessage);
        }
        catch (Exception)
        {
            return ServiceResult<bool>.Internal(DeleteFailedMessage);
        }
    }
}