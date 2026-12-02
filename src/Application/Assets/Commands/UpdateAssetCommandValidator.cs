using FluentValidation;

namespace Application.Assets.Commands;

public sealed class UpdateAssetCommandValidator : AbstractValidator<UpdateAssetCommand>
{
    public UpdateAssetCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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