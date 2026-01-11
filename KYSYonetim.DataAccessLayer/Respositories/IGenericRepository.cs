using System.Linq.Expressions;

namespace KYSYonetim.DataAccessLayer.Respositories
{
    public interface IGenericRepository<T> where T : class
    {
        // Sync Methods (Geriye dönük uyumluluk için korunuyor)
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);
        T? GetById(int id);
        List<T> GetAll();
        List<T> GetByFilter(Expression<Func<T, bool>> filter);
        T? GetSingleByFilter(Expression<Func<T, bool>> filter);
        void SaveChanges();

        // Async Methods
        Task AddAsync(T entity);
        Task DeleteAsync(T entity);
        Task UpdateAsync(T entity);
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<List<T>> GetByFilterAsync(Expression<Func<T, bool>> filter);
        Task<T?> GetSingleByFilterAsync(Expression<Func<T, bool>> filter);
        Task<int> SaveChangesAsync();
    }
}

