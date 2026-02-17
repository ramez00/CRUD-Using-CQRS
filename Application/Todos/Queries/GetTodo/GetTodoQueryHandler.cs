using Application.Common.Interfaces;
using Domain.Todos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Todos.Queries.GetTodo;

public sealed class GetTodoQueryHandler(IAppDbContext context) : IRequestHandler<GetTodoQuery, IEnumerable<Todo>>
{
    public async Task<IEnumerable<Todo>> Handle(GetTodoQuery request, CancellationToken cancellationToken)
    {
        var todos = await context.Todos.ToArrayAsync();
        return todos;
    }
}