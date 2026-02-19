using ExclusiveApi.Domain.Entities.Banners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExclusiveApi.Infrastructure.Persistence.Configurations;

public class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> entity)
    {
        entity.ToTable("Banners");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id)
              .ValueGeneratedOnAdd();

        entity.Property(x => x.Position)
              .HasMaxLength(100);

        entity.Property(x => x.MobileUrl)
              .HasMaxLength(500);

        entity.Property(x => x.DesktopUrl)
              .HasMaxLength(500);

        entity.Property(x => x.DesktopTargetUrl)
              .HasMaxLength(500);

        entity.Property(x => x.MobileTargetUrl)
              .HasMaxLength(500);

        entity.Property(x => x.CampaignName)
              .HasMaxLength(200);

        entity.Property(x => x.CreatedAt)
              .IsRequired();

        entity.Property(x => x.UpdatedAt);
    }
}
