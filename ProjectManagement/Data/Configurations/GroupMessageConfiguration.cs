using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class GroupMessageConfiguration : IEntityTypeConfiguration<GroupMessage>
    {
        public void Configure(EntityTypeBuilder<GroupMessage> builder)
        {
            builder.ToTable("GroupMessages");

            builder.HasKey(m => m.GroupMessageId);

            builder.Property(m => m.GroupMessageText)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnName("GroupMessageText");

            builder.Property(m => m.GroupMessageSentAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("GroupMessageSentAt");

            builder.Property(m => m.GroupMessageIsDeleted)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("GroupMessageIsDeleted");

            builder.HasOne(m => m.ChatGroup)
                .WithMany(g => g.GroupMessages)
                .HasForeignKey(m => m.ChatGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
