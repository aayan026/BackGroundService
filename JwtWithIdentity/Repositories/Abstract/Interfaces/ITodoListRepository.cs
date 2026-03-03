using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstract.Common;

namespace JwtWithIdentity.Repositories.Abstract.Interfaces
{
    public interface ITodoListRepository :IGenericRepository<ToDoItem>
    {
        Task<ToDoItem> GetByTitleAsync(string title);
        Task<ToDoItem> GetByTitleAndUserIdAsync(string title, string userId);
    }
}
