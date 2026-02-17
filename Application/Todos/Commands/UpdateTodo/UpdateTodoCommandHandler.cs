using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Todos;
using MediatR;

namespace Application.Todos.Commands.UpdateTodo;

public sealed class UpdateTodoCommandHandler(IAppDbContext context) : IRequestHandler<UpdateTodoCommand>
{
    public async Task Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
       var todo = await context.Todos.FindAsync(request.Id);

       if(todo is null)
            throw new NotFoundException(nameof(Todo),request.Id);

       todo.Completed = request.Completed;
       todo.Title = request.Title;

       await context.SaveChangesAsync(cancellationToken);  

    }
}