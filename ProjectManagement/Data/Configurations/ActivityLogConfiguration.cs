using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
    {
        public void Configure(EntityTypeBuilder<ActivityLog> builder)
        {
            builder.ToTable("ActivityLogs");

            builder.HasKey(a => a.ActivityLogId);

            builder.Property(a => a.ActivityLogType)
                .IsRequired()
                .HasColumnName("ActivityLogType");

            builder.Property(a => a.ActivityLogDescription)
                .HasMaxLength(500)
                .HasColumnName("ActivityLogDescription");

            builder.Property(a => a.ActivityLogCreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("ActivityLogCreatedAt");


            builder.HasOne(a => a.User)
                .WithMany(u => u.ActivityLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
