using Aduberaba.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aduberaba.Data.Maps;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Users");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Username)
            .HasMaxLength(50)
            .IsRequired();

        entity.HasIndex(x => x.Username)
            .IsUnique();

        entity.Property(x => x.Email)
            .HasMaxLength(256)
            .IsRequired();

        entity.HasIndex(x => x.Email)
            .IsUnique();

        entity.Property(x => x.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(x => x.Role)
            .HasMaxLength(20)
            .HasDefaultValue("member")
            .IsRequired();

        entity.Property(x => x.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(x => x.LastName)
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(x => x.Cpf)
            .HasMaxLength(14);

        entity.HasIndex(x => x.Cpf)
            .IsUnique()
            .HasFilter("[Cpf] IS NOT NULL");

        entity.Property(x => x.Phone)
            .HasMaxLength(20);

        entity.Property(x => x.BirthDate)
            .HasColumnType("date");

        entity.Property(x => x.IsMarried)
            .HasDefaultValue(false);

        entity.Property(x => x.Cargo)
            .HasMaxLength(100);

        entity.Property(x => x.IsActive)
            .HasDefaultValue(true);

        entity.Property(x => x.MustChangePassword)
            .HasDefaultValue(false);

        entity.Property(x => x.TemporaryPasswordExpiresAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        entity.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        entity.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        entity.HasOne(x => x.Congregation)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.CongregationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}