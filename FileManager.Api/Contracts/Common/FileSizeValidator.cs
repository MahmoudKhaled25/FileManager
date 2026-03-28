using FileManager.Api.Settings;
using FluentValidation;

namespace FileManager.Api.Contracts.Common;

public class FileSizeValidator : AbstractValidator<IFormFile>
{
    public FileSizeValidator()
    {
        RuleFor(x => x)
       .Must((request, context) => request.Length <= FileSettings.MaxFileSizeInBytes)
       .WithMessage($"File size must be less than {FileSettings.MaxFileSizeInMB} MB")
       .When(x => x is not null);
    }
}
