using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;

        public TodoController(TodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Todo>>> Get() => await _service.GetAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Todo>> Get(string id)
        {
            var todo = await _service.GetAsync(id);
            if (todo == null) return NotFound();
            return todo;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Todo todo)
        {
            // Log the received todo object
            Console.WriteLine($"Received Todo: Text={{todo.Text}}, Completed={{todo.Completed}}, Id={{todo.Id}}");

            // Log the raw request body for debugging
            using (var reader = new System.IO.StreamReader(Request.Body))
            {
                var rawBody = await reader.ReadToEndAsync();
                Console.WriteLine($"Raw request body: {rawBody}");
            }

            if (todo == null || string.IsNullOrWhiteSpace(todo.Text))
            {
                Console.WriteLine("Invalid Todo received.");
                return BadRequest("Invalid Todo object.");
            }
            await _service.CreateAsync(todo);
            return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] Todo todo)
        {
            await _service.UpdateAsync(id, todo);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
