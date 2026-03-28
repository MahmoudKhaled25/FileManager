using FileManager.Api.Contracts.Common;
using FileManager.Api.Settings;
using FluentValidation;

namespace FileManager.Api.Contracts;

public class UploadImageRequestValidator : AbstractValidator<UploadImageRequest>
{
    public UploadImageRequestValidator()
    {
        RuleFor(x => x.Image)
            .SetValidator(new BlockedSignaturesValidator())
            .SetValidator(new FileSizeValidator());

        RuleFor(x => x.Image)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.Image.FileName.ToLower());
                return FileSettings.AllowedImagesExtensions.Contains(extension);
            })
            .WithMessage("Not Allowed File Content")
            .When(x => x.Image is not null);

    }
}
