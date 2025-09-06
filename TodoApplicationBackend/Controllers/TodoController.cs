using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using TodoApp.Domain.Models;
using TodoApp.Domain.service;

namespace TodoApp.API
{
    [ApiController]
    [Route("[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        public TodoController(TodoService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create(TodoItem task)
        {
            var id = await _service.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id }, new { Id = id });
        }

        [HttpPut("{id:guid}/complete")]
        public async Task<IActionResult> Complete(Guid id)
        {
            await _service.CompleteAsync(id);
            return NoContent();
        }

        [HttpGet("ongoing")]
        public async Task<IActionResult> GetOngoing([FromQuery] int page = 1, [FromQuery] int pageSize = 5,
                                                    [FromQuery] string? search = null, [FromQuery] string? sortBy = null)
        {
            var tasks = await _service.GetOngoingAsync(page, pageSize, search, sortBy);
            return Ok(tasks);
        }

        [HttpGet("completed")]
        public async Task<IActionResult> GetCompleted([FromQuery] int page = 1, [FromQuery] int pageSize = 5,
                                                      [FromQuery] string? search = null, [FromQuery] string? sortBy = null)
        {
            var tasks = await _service.GetCompletedAsync(page, pageSize, search, sortBy);
            return Ok(tasks);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _service.GetByIdAsync(id);
            return task == null ? NotFound() : Ok(task);
        }
    }

}
