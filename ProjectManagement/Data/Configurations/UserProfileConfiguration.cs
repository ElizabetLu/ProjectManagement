using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");

            builder.HasKey(p => p.UserProfileId);

            builder.Property(p => p.UserProfileId)
                .HasColumnName("UserProfileId");

            builder.Property(p => p.UserId)
                .IsRequired()
                .HasColumnName("UserId");

            builder.Property(p => p.UserProfileFirstName)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("UserProfileFirstName");

            builder.Property(p => p.UserProfileLastName)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("UserProfileLastName");

            builder.Property(p => p.UserProfileRole)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnName("UserProfileRole");

            builder.HasOne(p => p.User)
                .WithOne(u => u.UserProfile)
                .HasForeignKey<UserProfile>(p => p.UserId);
        }
    }
}
