using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class ChatGroupMemberConfiguration : IEntityTypeConfiguration<ChatGroupMember>
    {
        public void Configure(EntityTypeBuilder<ChatGroupMember> builder)
        {
            builder.ToTable("ChatGroupMembers");

            builder.HasKey(m => m.ChatGroupMemberId);

            builder.HasIndex(m => new { m.ChatGroupId, m.UserId }).IsUnique();

            builder.HasOne(m => m.ChatGroup)
                .WithMany(g => g.ChatGroupMembers)
                .HasForeignKey(m => m.ChatGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
