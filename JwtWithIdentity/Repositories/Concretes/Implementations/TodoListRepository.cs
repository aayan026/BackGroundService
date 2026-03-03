using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstract.Interfaces;
using JwtWithIdentity.Repositories.Concretes.Common;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.Repositories.Concretes.Implementations
{
    public class TodoListRepository : GenericRepository<ToDoItem>, ITodoListRepository
    {
        public TodoListRepository(AppDbContext context) : base(context)
        {
        }

        //bu method bir istifadeciye aid olan todo itemi tapmaq ucundu. bunu yazmisig ki todo item yaradanda sadece bir istifadeci ucun yoxlanis edek ki bu todo-dan var ya yx. basqa userler eyni title yarada bilsinler
        
        public Task<ToDoItem> GetByTitleAndUserIdAsync(string title, string userId)
        {
            
            return _table.FirstOrDefaultAsync(x => x.Title == title && x.UserId == userId);
        }

        public async Task<ToDoItem> GetByTitleAsync(string title)
        {
            return await _table
                .FirstOrDefaultAsync(x => x.Title == title);
        }
    }
}
