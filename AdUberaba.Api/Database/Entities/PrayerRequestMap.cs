using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class PrayerRequestMap : IEntityTypeConfiguration<PrayerRequest>
{
    public void Configure(EntityTypeBuilder<PrayerRequest> entity)
    {
        entity.ToTable("PrayerRequests");
        entity.HasKey(request => request.Id);

        entity.Property(request => request.Name)
            .HasMaxLength(150);
        entity.Property(request => request.Email)
            .HasMaxLength(254);
        entity.Property(request => request.Phone)
            .HasMaxLength(20);
        entity.Property(request => request.Message)
            .HasMaxLength(800)
            .IsRequired();
        entity.Property(request => request.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(request => request.CreatedAt);
        entity.HasOne(request => request.Congregation)
            .WithMany(congregation => congregation.PrayerRequests)
            .HasForeignKey(request => request.CongregationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
