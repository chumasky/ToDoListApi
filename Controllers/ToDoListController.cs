using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListApi.Data;
using ToDoListApi.Models;

namespace ToDoListApi.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class ToDoListController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ToDoListController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddTask([FromBody] Tasks task)
        {
            if (task == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest("Fields can't be null");
            }
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return Ok(task);
        }

        [HttpGet]
        public async Task<IActionResult> GetTask()
        {
            var tasks = await _context.Tasks.ToListAsync();
            if (!tasks.Any())
            {
                return NotFound("There are no Tasks saved");
            }
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound($"Couldn't find Task {id}");
            }
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] Tasks updatedTask)
        {
            if (id != updatedTask.Id)
            {
                return BadRequest("ID mismatch");
            }
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound($"Couldn't find Task {id}");
            }
            task.Task = updatedTask.Task;
            task.Day = updatedTask.Day;

            await _context.SaveChangesAsync();
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound($"Couldn't find Task {id}");
            }
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> ClearTasks()
        {
            _context.Tasks.RemoveRange(_context.Tasks);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
