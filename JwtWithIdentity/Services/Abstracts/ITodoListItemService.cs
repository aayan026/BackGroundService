
using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstract.Interfaces;

namespace JwtWithIdentity.Services.Abstracts
{
    public interface ITodoListItemService
    {
        Task<IEnumerable<ToDoItem>> GetAllTodos();
        Task<ToDoItem> GetTodoById(int id);
        Task<bool> CreateTodo(TodoItemAddDto todoItem);
        //Task<bool> UpdateTodo(ToDoItem todoItem);
        Task<bool> DeleteTodo(int id);
        Task<bool> CompleteTodo(int id);

    }
}
