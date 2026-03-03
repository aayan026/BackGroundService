using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstract.Interfaces;
using JwtWithIdentity.Services.Abstracts;
using JwtWithIdentity.Validations.FluentValidations;

namespace JwtWithIdentity.Services.Concretes
{
    public class TodoListItemService : ITodoListItemService
    {
        private readonly ITodoListRepository _todoListRepository;

        public TodoListItemService(ITodoListRepository todoListRepository)
        {
            _todoListRepository = todoListRepository;
        }

        public async Task<bool> CreateTodo(TodoItemAddDto todoItem)
        {
            var find = await _todoListRepository
                .GetByTitleAndUserIdAsync(todoItem.Title,todoItem.UserId);

            if (find != null)
                return false;

            var validator = new TodoListItemValidator();

            var result = validator.Validate(todoItem);

            if (!result.IsValid)
                return false;
            var newTodoItem= new ToDoItem
            {
                Title = todoItem.Title,
                Description = todoItem.Description,
                UserId = todoItem.UserId,
                Expiredate = todoItem.Expiredate
            };
            await _todoListRepository.AddAsync(newTodoItem);
            await _todoListRepository.SaveChangeAsync();
            return true;
        }

        public async Task<bool> DeleteTodo(int id)
        {
            var find = await _todoListRepository.GetByIdAsync(id);

            if (find == null)
                return false;

            _todoListRepository.Delete(find);
            await _todoListRepository.SaveChangeAsync();
            return true;

        }

        public async Task<IEnumerable<ToDoItem>> GetAllTodos()
        {
            return await _todoListRepository.GetAllAsync();
        }

        public async Task<ToDoItem> GetTodoById(int id)
        {
            return await _todoListRepository.GetByIdAsync(id);
        }

        //public async Task<bool> UpdateTodo(TodoItemAddDto todoItem)
        //{
        //    var existing = await _todoListRepository.GetByIdAsync(todoItem.Id);
        //    if (existing == null)
        //        return false;

        //    var validator = new TodoListItemValidator();

        //    var result = validator.Validate(todoItem);

        //    if (!result.IsValid)
        //        return false;

        //    var find = await _todoListRepository.GetByTitleAndUserIdAsync(todoItem.Title, todoItem.UserId);
        //    if (find != null && find.Id!=todoItem.Id)
        //        return false;
        //    existing.Title = todoItem.Title;
        //    existing.Description = todoItem.Description;
        //    _todoListRepository.Update(existing);
        //    await _todoListRepository.SaveChangeAsync();
        //    return true;
        //}

        public async Task<bool> CompleteTodo(int id)
        {
            var existing = await _todoListRepository.GetByIdAsync(id);
            if (existing != null)
            {
                existing.IsCompleted = true;
                _todoListRepository.Update(existing);
                await _todoListRepository.SaveChangeAsync();
                return true;
            }
            return false;
        }
    }
}
