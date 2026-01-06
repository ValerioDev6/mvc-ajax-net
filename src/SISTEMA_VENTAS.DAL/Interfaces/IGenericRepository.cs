using System.Linq.Expressions;

namespace SISTEMA_VENTAS.DAL.Interfaces;

public interface IGenericRepository<TEntity>
    where TEntity : class
{
    Task<TEntity> GetEntityAsync(Expression<Func<TEntity, bool>> filter);

    Task<TEntity> CreateAsync(TEntity entity);

    Task<bool> UpdateAsync(TEntity entity);

    Task<bool> DeleteAsync(TEntity entity);

    Task<IQueryable<TEntity>> ConsultAsync(Expression<Func<TEntity, bool>> filter = null!);
}
