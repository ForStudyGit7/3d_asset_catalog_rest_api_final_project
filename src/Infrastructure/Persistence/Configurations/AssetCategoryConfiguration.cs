using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        builder.HasKey(ac => new { ac.AssetId, ac.CategoryId });

        builder.HasOne(ac => ac.Asset)
            .WithMany(a => a.Categories)
            .HasForeignKey(ac => ac.AssetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ac => ac.Category)
            .WithMany(c => c.Assets)
            .HasForeignKey(ac => ac.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}