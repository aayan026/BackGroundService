using JwtWithIdentity.Models.Entities.Common;

namespace JwtWithIdentity.Repositories.Abstract.Common
{
    public interface IGenericRepository<T> where T : BaseEntity, new()
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangeAsync();
    }
}
