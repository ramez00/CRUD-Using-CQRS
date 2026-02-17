using FluentValidation;

namespace Application.Todos.Commands.UpdateTodo;

public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
{
    public UpdateTodoCommandValidator()
    {
        RuleFor(p => p.Id).NotEmpty().WithMessage("Id should not be empty");
        RuleFor(b => b.Title).NotEmpty().WithMessage("Title should not be empty");
    }
}