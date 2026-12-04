using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PreviewImageConfiguration : IEntityTypeConfiguration<PreviewImage>
{
    public void Configure(EntityTypeBuilder<PreviewImage> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasOne(p => p.Asset)
            .WithMany(a => a.PreviewImages)
            .HasForeignKey(p => p.AssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}