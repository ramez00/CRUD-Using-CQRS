using FluentValidation;

namespace Application.Todos.Commands.DeleteTodo;

public class UpdateTodoCommandValidator : AbstractValidator<DeleteTodoCommand>
{
    public UpdateTodoCommandValidator()
    {
        RuleFor(p => p.Id).NotEmpty().WithMessage("Id should not be empty");
    }
}