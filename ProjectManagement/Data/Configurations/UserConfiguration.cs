using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.UserId);

            builder.Property(u => u.UserId)
                .HasColumnName("UserId");

            builder.Property(u => u.UserUsername)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("UserUsername");

            builder.Property(u => u.UserPassword)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("UserPassword");

            builder.Property(u => u.UserEmail)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("UserEmail");

            builder.Property(u => u.UserRole)
                .IsRequired()
                .HasDefaultValue(UserRole.User)
                .HasColumnName("UserRole");

            builder.Property(u => u.UserIsBlocked)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("UserIsBlocked");

            builder.Property(u => u.UserCreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("UserCreatedAt");

            builder.Property(u => u.UserSettingsJson)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("UserSettingsJson");

            builder.HasIndex(u => u.UserUsername).IsUnique();
            builder.HasIndex(u => u.UserEmail).IsUnique();
        }
    }
}
