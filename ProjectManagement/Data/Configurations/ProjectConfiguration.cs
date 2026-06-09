using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Data.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("Projects");

            builder.HasKey(p => p.ProjectId);

            builder.Property(p => p.ProjectName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("ProjectName");

            builder.Property(p => p.ProjectDescription)
                .HasMaxLength(500)
                .HasColumnName("ProjectDescription");

            builder.Property(p => p.ProjectStatus)
                .IsRequired()
                .HasDefaultValue(ProjectStatus.Active)
                .HasColumnName("ProjectStatus");

            builder.Property(p => p.ProjectCreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("ProjectCreatedAt");

            builder.Property(p => p.ProjectIsDeleted)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("ProjectIsDeleted");

            builder.HasOne(p => p.Owner)
                .WithMany(u => u.OwnedProjects)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
