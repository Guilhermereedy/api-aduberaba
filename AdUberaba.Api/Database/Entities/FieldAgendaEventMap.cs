using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class FieldAgendaEventMap : IEntityTypeConfiguration<FieldAgendaEvent>
{
    public void Configure(EntityTypeBuilder<FieldAgendaEvent> entity)
    {
        entity.ToTable("FieldAgendaEvents");
        entity.HasKey(fieldEvent => fieldEvent.Id);

        entity.Property(fieldEvent => fieldEvent.Title)
            .HasMaxLength(150)
            .IsRequired();
        entity.Property(fieldEvent => fieldEvent.Description)
            .HasMaxLength(1000);
        entity.Property(fieldEvent => fieldEvent.StartDate)
            .HasColumnType("datetime2")
            .IsRequired();
        entity.Property(fieldEvent => fieldEvent.EndDate)
            .HasColumnType("datetime2");
        entity.Property(fieldEvent => fieldEvent.Location)
            .HasMaxLength(200);
        entity.Property(fieldEvent => fieldEvent.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(fieldEvent => fieldEvent.UpdatedAt)
            .HasColumnType("datetime2");

        entity.HasIndex(fieldEvent => fieldEvent.StartDate);
    }
}
