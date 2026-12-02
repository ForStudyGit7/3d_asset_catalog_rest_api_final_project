using FluentValidation;

namespace Application.Assets.Commands;

public sealed class CreateAssetCommandValidator : AbstractValidator<CreateAssetCommand>
{
    public CreateAssetCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(3, 255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .Length(3, 500);

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();
    }
}