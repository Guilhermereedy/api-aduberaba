using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class MemberDocumentMap : IEntityTypeConfiguration<MemberDocument>
{
    public void Configure(EntityTypeBuilder<MemberDocument> entity)
    {
        entity.ToTable("MemberDocuments");
        entity.HasKey(document => document.Id);

        entity.Property(document => document.Kind)
            .HasConversion<int>()
            .IsRequired();
        entity.Property(document => document.OriginalFileName)
            .HasMaxLength(255)
            .IsRequired();
        entity.Property(document => document.StoredFileName)
            .HasMaxLength(64)
            .IsRequired();
        entity.Property(document => document.ContentType)
            .HasMaxLength(100)
            .IsRequired();
        entity.Property(document => document.FileSize)
            .IsRequired();
        entity.Property(document => document.UploadedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(document => document.MemberId)
            .IsUnique()
            .HasFilter("[Kind] = 1");

        entity.HasOne(document => document.Member)
            .WithMany(member => member.Documents)
            .HasForeignKey(document => document.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
