using FluentValidation;

namespace Application.PreviewImages.Commands;

public sealed class UploadPreviewImageCommandValidator : AbstractValidator<UploadPreviewImageCommand>
{
    public UploadPreviewImageCommandValidator()
    {
        RuleFor(x => x.AssetId)
            .NotEmpty();

        RuleFor(x => x.OriginalName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.Content)
            .NotNull();
    }
}