using FluentValidation;

namespace Application.Commands.Steps;

public class DeleteStepCommandValidator : AbstractValidator<DeleteStepCommand>
{
    public DeleteStepCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}