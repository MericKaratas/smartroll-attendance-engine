using AttendanceEngine.DataService.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AttendanceEngine.DataService.Repositories.Common;


public class RepositoryBase<TK, TV>(AttendanceContext context, ILogger logger) : IRepository<TK, TV> where TV : class
{
    protected readonly ILogger Logger = logger;
    public DbSet<TV> Table { get; } = context.Set<TV>();

    public virtual async Task<IEnumerable<TV>> All()
    {
        return await Table.ToListAsync();
    }

    public virtual async Task<TV?> GetByKey(TK key)
    {
        return await Table.FindAsync(key);
    }
    

    public virtual async Task<bool> Add(TV entity)
    {
        var result = await Table.AddAsync(entity);
        return result.State == EntityState.Added;
    }

    public virtual Task<bool> Update(TV entity)
    {
        try
        {
            Table.Update(entity);
            return Task.FromResult(true);
        }
        catch (Exception e)
        {
            Logger.LogError(e, "{Repository} Failed to update entity.", GetType().Name);
            return Task.FromResult(false);
        }
    }

    public async Task<bool> IsExist(TK key)
    {
        return await GetByKey(key) != null;
    }

    public virtual Task<bool> Delete(TV entity)
    {
        try
        {
            Table.Remove(entity);
            return Task.FromResult(true);
        }
        catch (Exception e)
        {
            Logger.LogError(e, "{Repository} Failed to delete entity.", GetType().Name);
            return Task.FromResult(false);
        }
    }

    public virtual async Task<bool> Delete(TK key)
    {
        try
        {
            var entity = await Table.FindAsync(key);
            if (entity == null) return false;
            await Delete(entity);
            return true;
        }
        catch (Exception e)
        {
            Logger.LogError(e, "{Repository} Failed to delete entity.", GetType().Name);
            return false;
        }
    }
}