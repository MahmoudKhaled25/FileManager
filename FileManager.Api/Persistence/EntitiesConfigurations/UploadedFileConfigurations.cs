using FileManager.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FileManager.Api.Persistence.EntitiesConfigurations;

public class UploadedFileConfigurations : IEntityTypeConfiguration<UploadedFile>
{
    public void Configure(EntityTypeBuilder<UploadedFile> builder)
    {
        builder.Property(e => e.FileName)
            .HasMaxLength(250);

        builder.Property(e => e.StoredFileName)
            .HasMaxLength(250);

        builder.Property(e => e.ContentType)
             .HasMaxLength(50);

        builder.Property(e => e.FileExtension)
            .HasMaxLength(10);
    }
}
