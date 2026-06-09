using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Data.Configurations
{
    public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder.ToTable("ProjectTasks");

            builder.HasKey(t => t.ProjectTaskId);

            builder.Property(t => t.ProjectTaskTitle)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("ProjectTaskTitle");

            builder.Property(t => t.ProjectTaskDescription)
                .HasMaxLength(500)
                .HasColumnName("ProjectTaskDescription");

            builder.Property(t => t.ProjectTaskStatus)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(ProjectTaskStatus.Todo)
                .HasColumnName("ProjectTaskStatus");

            builder.Property(t => t.ProjectTaskPriority)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(ProjectTaskPriority.Medium)
                .HasColumnName("ProjectTaskPriority");

            builder.Property(t => t.ProjectTaskDeadline)
                .HasColumnName("ProjectTaskDeadline");

            builder.Property(t => t.ProjectTaskCreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("ProjectTaskCreatedAt");
            builder.Property(t => t.SprintId)
                .HasColumnName("SprintId");

            builder.Property(t => t.ProjectTaskIsDeleted)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("ProjectTaskIsDeleted");

            builder.HasOne(t => t.Sprint)
                .WithMany(s => s.ProjectTasks)
                .HasForeignKey(t => t.SprintId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.Project)
                .WithMany(p => p.ProjectTasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.AssignedUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
