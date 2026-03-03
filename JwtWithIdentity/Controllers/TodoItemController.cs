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

        [Authorize]
        [HttpPost("Create")]
        public IActionResult Create([FromBody] TodoItemAddDto todoItem)
        {
            _todoItemService.CreateTodo(todoItem);
            return Ok("Todo item created...");
        }
    }
}
