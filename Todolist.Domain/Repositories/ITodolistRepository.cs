using Todolist.Domain.Entities;

namespace Todolist.Domain.Repositories
{
    public interface ITodolistRepository
    {
        public Task CreateTodolistAsync(TodoItem entry);
        public Task UpdateTodolistAsync(TodoItem entry);
        public Task DeleteTodolistAsync(Guid id);
        public Task<List<TodoItem>> GetTodolistAsync(DateTime creatDate);
        public Task<TodoItem> GetTodolistByIdAsync(Guid id);


    }
}
