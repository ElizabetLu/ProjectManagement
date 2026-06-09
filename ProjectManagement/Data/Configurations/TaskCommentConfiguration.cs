using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
    {
        public void Configure(EntityTypeBuilder<TaskComment> builder)
        {
            builder.ToTable("TaskComments");

            builder.HasKey(c => c.TaskCommentId);

            builder.Property(c => c.TaskCommentText)
                .IsRequired()
                .HasMaxLength(1000)
                .HasColumnName("TaskCommentText");

            builder.Property(c => c.TaskCommentCreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("TaskCommentCreatedAt");

            builder.Property(c => c.TaskCommentIsDeleted)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("TaskCommentIsDeleted");

            builder.HasOne(c => c.ProjectTask)
                .WithMany(t => t.TaskComments)
                .HasForeignKey(c => c.ProjectTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
