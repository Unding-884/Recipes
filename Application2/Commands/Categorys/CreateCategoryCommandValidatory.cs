using FluentValidation;

namespace Application.Commands.Categorys;

public class CreateCategoryCommandValidatory : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidatory()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
    }
}