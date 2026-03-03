using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Services.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemController : ControllerBase
    {
        private readonly ITodoListItemService _todoItemService;

        public TodoItemController(ITodoListItemService todoItemService)
        {
            _todoItemService = todoItemService;
        }

        [Authorize]
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] TodoItemAddDto todoItem)
        {
            if (todoItem == null)
            {
                return BadRequest("TodoItem cannot be null");
            }

            var created = await _todoItemService.CreateTodo(todoItem);

            if (!created)
                return BadRequest("Todo item could not be created. Maybe duplicate or invalid.");

            return Ok("Todo item created...");
        }
    }
}
