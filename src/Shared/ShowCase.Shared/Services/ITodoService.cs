using ShowCase.Shared.Models;

namespace ShowCase.Shared.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem> AddAsync(string title);
    Task ToggleAsync(int id);
    Task DeleteAsync(int id);
}
