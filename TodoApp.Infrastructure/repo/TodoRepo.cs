
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Models;

namespace TodoApp.Domain.repo
{
    public class TodoRepo : ITodoRepo
    {
        private readonly TodoListDbContext _db;
        public TodoRepo(TodoListDbContext db) => _db = db;

        public async Task AddAsync(TodoItem task) => await _db.TodoItems.AddAsync(task);
        public async Task<TodoItem?> GetByIdAsync(Guid id) => await _db.TodoItems.FindAsync(id);

        public async Task<IEnumerable<TodoItem>> GetOngoingAsync(int skip, int take, string? search, string? sortBy)
        {
            var query = _db.TodoItems.Where(t => !t.IsCompleted);
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Name.Contains(search));

            query = sortBy switch
            {
                "priority" => query.OrderBy(t => t.Priority),
                "deadline" => query.OrderBy(t => t.DeadlineDate),
                _ => query.OrderBy(t => t.CreatedDate)
            };

            return await query.Skip(skip).Take(take).ToListAsync();
        }

        public async Task<IEnumerable<TodoItem>> GetCompletedAsync(int skip, int take, string? search, string? sortBy)
        {
            var query = _db.TodoItems.Where(t => t.IsCompleted);
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Name.Contains(search));

            query = sortBy switch
            {
                "priority" => query.OrderBy(t => t.Priority),
                "deadline" => query.OrderBy(t => t.DeadlineDate),
                _ => query.OrderBy(t => t.CreatedDate)
            };

            return await query.Skip(skip).Take(take).ToListAsync();
        }

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();

        public Task<int> CountOngoingAsync()
        {
            throw new NotImplementedException();
        }

        public Task<int> CountCompletedAsync()
        {
            throw new NotImplementedException();
        }
    }
}
