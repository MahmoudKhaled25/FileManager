using FileManager.Api.Contracts.Common;
using FileManager.Api.Settings;
using FluentValidation;
using System.Data;
using System.Security.Cryptography.Xml;

namespace FileManager.Api.Contracts;

public class UploadFileRequestValidator : AbstractValidator<UploadFileRequest>
{
    public UploadFileRequestValidator()
    {
        RuleFor(x => x.File)
            .SetValidator(new FileSizeValidator());

        RuleFor(x => x.File)
          .SetValidator(new BlockedSignaturesValidator());

    }
}
 