using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class PrivateMessageConfiguration : IEntityTypeConfiguration<PrivateMessage>
    {
        public void Configure(EntityTypeBuilder<PrivateMessage> builder)
        {
            builder.ToTable("PrivateMessages");

            builder.HasKey(m => m.PrivateMessageId);

            builder.Property(m => m.PrivateMessageText)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnName("PrivateMessageText");

            builder.Property(m => m.PrivateMessageSentAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("PrivateMessageSentAt");

            builder.Property(m => m.PrivateMessageIsRead)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("PrivateMessageIsRead");

            builder.Property(m => m.PrivateMessageIsDeleted)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("PrivateMessageIsDeleted");

            builder.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
