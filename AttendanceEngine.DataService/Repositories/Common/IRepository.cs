using Microsoft.EntityFrameworkCore;

namespace AttendanceEngine.DataService.Repositories.Common;

public interface IRepository<in TKey, TEntity> where TEntity : class
{
    DbSet<TEntity> Table { get; }
    Task<IEnumerable<TEntity>> All();
    Task<TEntity?> GetByKey(TKey key);
    Task<bool> Add(TEntity entity);
    Task<bool> Update(TEntity entity);
    
    Task<bool> IsExist(TKey key);
    
    Task<bool> Delete(TEntity entity);
    Task<bool> Delete(TKey key);
}