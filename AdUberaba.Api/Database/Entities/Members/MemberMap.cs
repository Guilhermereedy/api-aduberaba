using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public sealed class MemberMap : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> entity)
    {
        entity.ToTable("Members");
        entity.HasKey(member => member.Id);

        entity.Property(member => member.FirstName)
            .HasMaxLength(100)
            .IsRequired();
        entity.Property(member => member.LastName)
            .HasMaxLength(150)
            .IsRequired();
        entity.Property(member => member.Phone)
            .HasMaxLength(20)
            .IsRequired();
        entity.Property(member => member.Email)
            .HasMaxLength(254);
        entity.Property(member => member.Cpf)
            .HasMaxLength(14)
            .IsRequired();
        entity.HasIndex(member => member.Cpf)
            .IsUnique();
        entity.Property(member => member.DocumentId)
            .HasMaxLength(50)
            .IsRequired();
        entity.Property(member => member.Cep)
            .HasMaxLength(9)
            .IsRequired();
        entity.Property(member => member.Address)
            .HasMaxLength(200)
            .IsRequired();
        entity.Property(member => member.City)
            .HasMaxLength(100)
            .IsRequired();
        entity.Property(member => member.State)
            .HasMaxLength(2)
            .IsRequired();
        entity.Property(member => member.IsActive)
            .HasDefaultValue(true);
        entity.Property(member => member.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(member => member.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        entity.HasOne(member => member.Congregation)
            .WithMany(congregation => congregation.Members)
            .HasForeignKey(member => member.CongregationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
