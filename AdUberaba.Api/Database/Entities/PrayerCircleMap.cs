using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class PrayerCircleMap : IEntityTypeConfiguration<PrayerCircle>
{
    public void Configure(EntityTypeBuilder<PrayerCircle> entity)
    {
        entity.ToTable("PrayerCircles");
        entity.HasKey(circle => circle.Id);

        entity.Property(circle => circle.Name)
            .HasMaxLength(150)
            .IsRequired();
        entity.Property(circle => circle.Neighborhood)
            .HasMaxLength(100)
            .IsRequired();
        entity.Property(circle => circle.MeetingSchedule)
            .HasMaxLength(100);
        entity.Property(circle => circle.Address)
            .HasMaxLength(250);
        entity.Property(circle => circle.Description)
            .HasMaxLength(500);
        entity.Property(circle => circle.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(circle => circle.UpdatedAt)
            .HasColumnType("datetime2");

        entity.HasIndex(circle => circle.Neighborhood);
    }
}
