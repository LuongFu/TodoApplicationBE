using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Models;
using TodoApp.Domain.repo;

namespace TodoApp.Domain.service
{
    public class TodoService
    {
        private readonly ITodoRepo _repo;
        public TodoService(ITodoRepo repo) => _repo = repo;

        public async Task<Guid> CreateAsync(TodoItem task)
        {
            await _repo.AddAsync(task);
            await _repo.SaveChangesAsync();
            return task.Id;
        }

        public async Task CompleteAsync(Guid id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) throw new Exception("Task not found");
            task.IsCompleted = true;
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<TodoItem>> GetOngoingAsync(int page, int pageSize, string? search, string? sortBy)
            => await _repo.GetOngoingAsync((page - 1) * pageSize, pageSize, search, sortBy);

        public async Task<IEnumerable<TodoItem>> GetCompletedAsync(int page, int pageSize, string? search, string? sortBy)
            => await _repo.GetCompletedAsync((page - 1) * pageSize, pageSize, search, sortBy);

        public async Task<TodoItem?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);
    }

}
