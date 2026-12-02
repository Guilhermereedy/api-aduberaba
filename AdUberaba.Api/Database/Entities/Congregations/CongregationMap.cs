using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class CongregationMap : IEntityTypeConfiguration<Congregation>
{
    public void Configure(EntityTypeBuilder<Congregation> entity)
    {
        entity.ToTable("Congregations");
        entity.HasKey(congregation => congregation.Id);

        entity.Property(congregation => congregation.Name)
            .HasMaxLength(150)
            .IsRequired();
        entity.Property(congregation => congregation.Address)
            .HasMaxLength(250)
            .IsRequired();
        entity.Property(congregation => congregation.Neighborhood)
            .HasMaxLength(100);
        entity.Property(congregation => congregation.City)
            .HasMaxLength(100)
            .IsRequired();
        entity.Property(congregation => congregation.State)
            .HasMaxLength(2)
            .IsRequired();
        entity.Property(congregation => congregation.Cep)
            .HasMaxLength(9);
        entity.Property(congregation => congregation.Latitude)
            .HasColumnType("decimal(9,6)");
        entity.Property(congregation => congregation.Longitude)
            .HasColumnType("decimal(9,6)");
        entity.Property(congregation => congregation.Phone)
            .HasMaxLength(20);
        entity.Property(congregation => congregation.Responsible)
            .HasMaxLength(150);
        entity.Property(congregation => congregation.ServiceTime)
            .HasMaxLength(200);
        entity.Property(congregation => congregation.YoutubeChannel)
            .HasMaxLength(250);
        entity.Property(congregation => congregation.InstagramAccount)
            .HasMaxLength(250);
        entity.Property(congregation => congregation.IsActive)
            .HasDefaultValue(true);
        entity.Property(congregation => congregation.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(congregation => congregation.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        entity.HasMany(congregation => congregation.Users)
            .WithOne(user => user.Congregation)
            .HasForeignKey(user => user.CongregationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
