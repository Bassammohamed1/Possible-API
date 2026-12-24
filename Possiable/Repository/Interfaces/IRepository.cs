using System.Linq.Expressions;

namespace Possiable.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> Get(int id);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match);
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match);
        Task<T> Add(T entity);
        T Update(T entity);
        T Delete(T entity);
    }
}
