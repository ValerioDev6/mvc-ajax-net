using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : class
{
    private readonly DbSystemSalesBasicContext _context;

    public GenericRepository(DbSystemSalesBasicContext context)
    {
        _context = context;
    }

    public async Task<TEntity> GetEntityAsync(Expression<Func<TEntity, bool>> filter)
    {
        try
        {
            var entity = await _context.Set<TEntity>().FirstOrDefaultAsync(filter);
            return entity!;
        }
        catch
        {
            throw;
        }
    }

    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        try
        {
            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        try
        {
            _context.Set<TEntity>().Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(TEntity entity)
    {
        try
        {
            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IQueryable<TEntity>> ConsultAsync(
        Expression<Func<TEntity, bool>> filter = null!
    )
    {
        try
        {
            IQueryable<TEntity> query =
                filter == null ? _context.Set<TEntity>() : _context.Set<TEntity>().Where(filter);
            return query;
        }
        catch
        {
            throw;
        }
    }
}
