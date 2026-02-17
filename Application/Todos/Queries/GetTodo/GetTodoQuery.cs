using Domain.Todos;
using MediatR;

namespace Application.Todos.Queries.GetTodo;

public sealed record GetTodoQuery() : IRequest<IEnumerable<Todo>>;