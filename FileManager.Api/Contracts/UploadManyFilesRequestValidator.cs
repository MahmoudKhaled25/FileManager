using FileManager.Api.Contracts.Common;
using FluentValidation;

namespace FileManager.Api.Contracts;

public class UploadManyFilesRequestValidator : AbstractValidator<UploadManyFilesRequest>
{
    public UploadManyFilesRequestValidator()
    {
       RuleForEach(x => x.Files)
            .SetValidator(new FileSizeValidator());

        RuleForEach(x => x.Files)
            .SetValidator(new BlockedSignaturesValidator());
    }
}
