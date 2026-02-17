using FluentValidation;

namespace Application.Todos.Commands.CreateTodo;

public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
{
    public CreateTodoCommandValidator()
    {
        RuleFor(b => b.Title).NotEmpty().WithMessage("Title should not br empty");
    }
}