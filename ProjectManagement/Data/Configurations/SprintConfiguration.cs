using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Data.Configurations
{
    public class SprintConfiguration : IEntityTypeConfiguration<Sprint>
    {
        public void Configure(EntityTypeBuilder<Sprint> builder)
        {
            builder.ToTable("Sprints");
            builder.HasKey(s => s.SprintId);

            builder.Property(s => s.ProjectId)
                  .IsRequired()
                  .HasColumnName("ProjectId");

            builder.Property(s => s.SprintName)
                  .IsRequired()
                  .HasMaxLength(100)
                  .HasColumnName("SprintName");

            builder.Property(s => s.SprintGoal)
                  .HasMaxLength(500)
                  .HasColumnName("SprintGoal");

            builder.Property(s => s.SprintStartDate)
                  .IsRequired()
                  .HasColumnName("SprintStartDate");

            builder.Property(s => s.SprintEndDate)
                  .IsRequired()
                  .HasColumnName("SprintEndDate");

            builder.Property(s => s.SprintStatus)
                  .IsRequired()
                  .HasConversion<int>()
                  .HasDefaultValue(SprintStatus.Planned)
                  .HasColumnName("SprintStatus");

            builder.HasOne(s => s.Project)
                  .WithMany(p => p.Sprints)
                  .HasForeignKey(s => s.ProjectId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
