using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class ProjectNoteConfiguration : IEntityTypeConfiguration<ProjectNote>
    {
        public void Configure(EntityTypeBuilder<ProjectNote> builder)
        {
            builder.ToTable("ProjectNotes");
            builder.HasKey(n => n.ProjectNoteId);

            builder.Property(n => n.ProjectId)
                  .IsRequired()
                  .HasColumnName("ProjectId");

            builder.Property(n => n.CreatedByUserId)
                  .IsRequired()
                  .HasColumnName("CreatedByUserId");

            builder.Property(n => n.ProjectNoteTitle)
                  .IsRequired()
                  .HasMaxLength(100)
                  .HasColumnName("ProjectNoteTitle");

            builder.Property(n => n.ProjectNoteContent)
                  .IsRequired()
                  .HasColumnName("ProjectNoteContent");

            builder.Property(n => n.CreatedAt)
                  .IsRequired()
                  .HasDefaultValueSql("GETDATE()")
                  .HasColumnName("CreatedAt");

            builder.Property(n => n.UpdatedAt)
                  .HasColumnName("UpdatedAt");

            builder.Property(n => n.IsDeleted)
                  .IsRequired()
                  .HasDefaultValue(false)
                  .HasColumnName("IsDeleted");

            builder.HasOne(n => n.Project)
                .WithMany(p => p.ProjectNotes)
                .HasForeignKey(n => n.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.CreatedByUser)
                .WithMany()
                .HasForeignKey(n => n.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
