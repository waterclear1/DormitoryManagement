using System.Linq.Expressions;

namespace Dormitory.Data.Repositories
{
    public interface IGenericRepositoryAsync<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string includeProperties = "");
        Task<T?> GetByIdAsync(object id);
        Task InsertAsync(T entity);
        void Update(T entity);
        Task DeleteAsync(object id);
    }
}
