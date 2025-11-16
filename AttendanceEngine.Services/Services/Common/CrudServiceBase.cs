using AttendanceEngine.DataService.Data;

namespace AttendanceEngine.Services.Services.Common;

public class CrudServiceBase<TKey, TEntity, TCreateDto, TUpdateDto, TReadDto>
    : ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto>
    where TEntity : class
{
 private readonly IRepository<TKey, TEntity> _repository;
        private readonly Func<TCreateDto, TEntity> _mapCreateToEntity;
        private readonly Action<TUpdateDto, TEntity> _mapUpdateToEntity;
        private readonly Func<TEntity, TReadDto> _mapEntityToRead;

        public CrudServiceBase(
            IRepository<TKey, TEntity> repository,
            Func<TCreateDto, TEntity> mapCreateToEntity,
            Action<TUpdateDto, TEntity> mapUpdateToEntity,
            Func<TEntity, TReadDto> mapEntityToRead)
        {
            _repository = repository;
            _mapCreateToEntity = mapCreateToEntity;
            _mapUpdateToEntity = mapUpdateToEntity;
            _mapEntityToRead = mapEntityToRead;
        }

        public async Task<ServiceResult<IEnumerable<TReadDto>>> GetAllAsync()
        {
            var entities = await _repository.All();
            var dtoList = entities.Select(_mapEntityToRead);
            return ServiceResult<IEnumerable<TReadDto>>.Ok(dtoList);
        }

        public async Task<ServiceResult<TReadDto>> GetByIdAsync(TKey id)
        {
            var entity = await _repository.GetByKey(id);
            if (entity is null) return ServiceResult<TReadDto>.Fail("Entity not found.");

            var dto = _mapEntityToRead(entity);
            return ServiceResult<TReadDto>.Ok(dto);
        }

        public async Task<ServiceResult<TReadDto>> CreateAsync(TCreateDto dto)
        {
            var entity = _mapCreateToEntity(dto);

            var success = await _repository.Add(entity);
            if (!success) return ServiceResult<TReadDto>.Fail("Failed to create entity.");

            var readDto = _mapEntityToRead(entity);
            return ServiceResult<TReadDto>.Ok(readDto);
        }

        public async Task<ServiceResult<bool>> UpdateAsync(TKey id, TUpdateDto dto)
        {
            var entity = await _repository.GetByKey(id);
            if (entity is null)
                return ServiceResult<bool>.Fail("Entity not found.");

            _mapUpdateToEntity(dto, entity);

            var success = await _repository.Update(entity);
            return success ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Failed to update entity.");
        }

        public async Task<ServiceResult<bool>> DeleteAsync(TKey id)
        {
            var exists = await _repository.IsExist(id);
            if (!exists)
                return ServiceResult<bool>.Fail("Entity not found.");

            var success = await _repository.Delete(id);
            return success ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Failed to delete entity");
        }
}