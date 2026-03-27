using FileManager.Api.Settings;
using FluentValidation;

namespace FileManager.Api.Contracts;

public class UploadFileRequestValidator : AbstractValidator<UploadFileRequest>
{
    public UploadFileRequestValidator()
    {
        RuleFor(x => x.File)
            .Must((request, context) => request.File.Length <= FileSettings.MaxFileSizeInBytes)
            .WithMessage($"File size must be less than {FileSettings.MaxFileSizeInMB} MB")
            .When(x => x.File is not null);
    }
}
