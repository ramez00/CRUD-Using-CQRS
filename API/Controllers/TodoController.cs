using API.Requests;
using Application.Todos.Commands.CreateTodo;
using Application.Todos.Commands.DeleteTodo;
using Application.Todos.Commands.UpdateTodo;
using Application.Todos.Queries.GetTodo;
using Application.Todos.Queries.GetTodoById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await mediator.Send(new GetTodoQuery()));

    [HttpGet("{Id:guid}",Name = "GetById")]
    public async Task<IActionResult> Get(Guid Id)
    {
        var res = await mediator.Send(new GetTodoByIdQuery(Id));
        return res is null ? NotFound() : Ok(res);       
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoRequest request)
    {
        var command = new CreateTodoCommand(request.Title);
         var id = await mediator.Send(command);

        return CreatedAtRoute("GetById",new {id} ,null);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid Id,UpdateTodoRequest request)
    {
        var command = new UpdateTodoCommand(Id,request.Title,request.Completed);

         await mediator.Send(command);

        return NoContent();
    }

     [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid Id)
    {
        var command = new DeleteTodoCommand(Id);

         await mediator.Send(command);

        return NoContent();
    }
}