using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Models;

namespace TodoApp.Domain.repo
{
    public interface ITodoRepo
    {
        Task AddAsync(TodoItem task);
        Task<TodoItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<TodoItem>> GetOngoingAsync(int skip, int take, string? search, string? sortBy);
        Task<IEnumerable<TodoItem>> GetCompletedAsync(int skip, int take, string? search, string? sortBy);
        Task<int> CountOngoingAsync();
        Task<int> CountCompletedAsync();
        Task SaveChangesAsync();
    }

}
