using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Models;

namespace ProjectManagement.Data.Configurations
{
    public class ChatGroupConfiguration : IEntityTypeConfiguration<ChatGroup>
    {
        public void Configure(EntityTypeBuilder<ChatGroup> builder)
        {
            builder.ToTable("ChatGroups");

            builder.HasKey(g => g.ChatGroupId);

            builder.Property(g => g.ChatGroupName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("ChatGroupName");


            builder.HasOne(g => g.Project)
                .WithMany(p => p.ChatGroups)
                .HasForeignKey(g => g.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(g => g.CreatedByUser)
                .WithMany()
                .HasForeignKey(g => g.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
