using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Data.Configurations
{
    public class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.ToTable("ProjectMembers");

            builder.HasKey(pm => pm.ProjectMemberId);

            builder.Property(pm => pm.ProjectMemberRole)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(ProjectMemberRole.Developer)
                .HasColumnName("ProjectMemberRole");


            builder.HasIndex(pm => new { pm.ProjectId, pm.UserId })
                   .IsUnique();

            builder.HasOne(pm => pm.Project)
                .WithMany(p => p.ProjectMembers)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pm => pm.User)
                .WithMany(u => u.ProjectMembers)
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
