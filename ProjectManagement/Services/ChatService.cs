using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class ChatService
    {
        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public class UserResult : BusinessLogicResultBase
        {
            public User? User { get; set; }
        }

        public class ChatGroupResult : BusinessLogicResultBase
        {
            public ChatGroup? ChatGroup { get; set; }
        }

        public async Task<ActionResult> SendPrivateMessageAsync(int senderId, int receiverId, string text)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                PrivateMessage message = new PrivateMessage
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    PrivateMessageText = text,
                    PrivateMessageSentAt = DateTime.Now,
                    PrivateMessageIsRead = false,
                    PrivateMessageIsDeleted = false
                };

                ActivityLog log = new ActivityLog
                {
                    UserId = senderId,
                    ActivityLogType = ActivityType.SendMessage,
                    ActivityLogDescription = "Sent private message",
                    ActivityLogCreatedAt = DateTime.Now
                };

                await dbContext.PrivateMessages.AddAsync(message);
                await dbContext.ActivityLogs.AddAsync(log);
                await dbContext.SaveChangesAsync();

                result.SuccessMessage = "Message sent.";
                return result;
            }
        }

        public async Task<List<PrivateMessage>> GetPrivateConversationPagedAsync(int userId1, int userId2, int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.PrivateMessages
                    .Include(m => m.Sender)
                    .Where(m => m.PrivateMessageIsDeleted == false)
                    .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) || (m.SenderId == userId2 && m.ReceiverId == userId1))
                    .OrderBy(m => m.PrivateMessageSentAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        public async Task<List<PrivateMessage>> GetNewPrivateMessagesAsync(int userId1, int userId2, DateTime afterTime)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.PrivateMessages
                    .Include(m => m.Sender)
                    .Where(m => m.PrivateMessageIsDeleted == false)
                    .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) || (m.SenderId == userId2 && m.ReceiverId == userId1))
                    .Where(m => m.PrivateMessageSentAt > afterTime) // returns messages after last time check
                    .OrderBy(m => m.PrivateMessageSentAt)
                    .ToListAsync();
            }
        }

        public async Task<List<PrivateMessage>> GetUnreadPrivateMessagesAsync(int receiverId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.PrivateMessages
                    .Include(m => m.Sender)
                    .Where(m => m.ReceiverId == receiverId && m.PrivateMessageIsRead == false && m.PrivateMessageIsDeleted == false)
                    .OrderBy(m => m.PrivateMessageSentAt)
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> MarkMessagesAsReadAsync(int senderId, int receiverId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                await dbContext.Database.ExecuteSqlRawAsync(
                    "EXEC sp_MarkPrivateMessagesAsRead {0}, {1}", senderId, receiverId);

                result.SuccessMessage = "Messages marked as read.";
                return result;
            }
        }

        public async Task<ActionResult> SendGroupMessageAsync(int chatGroupId, int senderId, string text)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                ChatGroup? group = await dbContext.ChatGroups
                    .Include(g => g.Project)
                    .FirstOrDefaultAsync(g => g.ChatGroupId == chatGroupId);

                bool isGroupMember = await dbContext.ChatGroupMembers
                    .AnyAsync(m => m.ChatGroupId == chatGroupId && m.UserId == senderId);

                if (group == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Group not found.";
                }
                else if (!isGroupMember)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only group members can send messages to this group.";
                }
                else if (group.Project != null && group.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project group messages can be sent only in active projects.";
                }
                else
                {
                    GroupMessage message = new GroupMessage
                    {
                        ChatGroupId = chatGroupId,
                        SenderId = senderId,
                        GroupMessageText = text,
                        GroupMessageSentAt = DateTime.Now,
                        GroupMessageIsDeleted = false
                    };

                    ActivityLog log = new ActivityLog
                    {
                        UserId = senderId,
                        ActivityLogType = ActivityType.SendMessage,
                        ActivityLogDescription = "Sent group message",
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.GroupMessages.AddAsync(message);
                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();

                    result.SuccessMessage = "Group message sent.";
                }

                return result;
            }
        }

        public async Task<List<GroupMessage>> GetGroupMessagesPagedAsync(int chatGroupId, int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.GroupMessages
                    .Include(m => m.Sender)
                    .Where(m => m.ChatGroupId == chatGroupId && m.GroupMessageIsDeleted == false)
                    .OrderBy(m => m.GroupMessageSentAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        public async Task<List<GroupMessage>> GetNewGroupMessagesAsync(int chatGroupId, DateTime afterTime)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.GroupMessages
                    .Include(m => m.Sender)
                    .Where(m => m.ChatGroupId == chatGroupId && m.GroupMessageIsDeleted == false)
                    .Where(m => m.GroupMessageSentAt > afterTime)
                    .OrderBy(m => m.GroupMessageSentAt)
                    .ToListAsync();
            }
        }

        public async Task<List<ChatGroup>> GetMyGroupsAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ChatGroups
                    .Include(g => g.ChatGroupMembers)
                    .Where(g => g.ChatGroupMembers.Any(m => m.UserId == userId))
                    .OrderBy(g => g.ChatGroupName)
                    .ToListAsync();
            }
        }

        public async Task<UserResult> GetUserByUsernameAsync(string username)
        {
            using (var dbContext = new AppDbContext())
            {
                UserResult result = new UserResult();
                User? user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserUsername == username);

                if (user == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "User not found.";
                }
                else
                {
                    result.User = user;
                }

                return result;
            }
        }

        public async Task<ChatGroupResult> GetChatGroupByIdAsync(int chatGroupId)
        {
            using (var dbContext = new AppDbContext())
            {
                ChatGroupResult result = new ChatGroupResult();
                ChatGroup? group = await dbContext.ChatGroups
                    .Include(g => g.ChatGroupMembers)
                    .FirstOrDefaultAsync(g => g.ChatGroupId == chatGroupId);

                if (group == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Group not found.";
                }
                else
                {
                    result.ChatGroup = group;
                }

                return result;
            }
        }

        public async Task<List<User>> GetConversationPartnersAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                List<int> partnerIds = await dbContext.PrivateMessages
                    .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                    .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                    .Distinct() // removes dublicates
                    .ToListAsync();

                return await dbContext.Users
                    .Where(u => partnerIds.Contains(u.UserId))
                    .OrderBy(u => u.UserUsername)
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> AddMemberToGroupAsync(int chatGroupId, int userId, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ChatGroup? group = await dbContext.ChatGroups.FirstOrDefaultAsync(g => g.ChatGroupId == chatGroupId);

                if (group == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Group not found.";
                }
                else if (group.CreatedByUserId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only group creator can add members.";
                }
                else
                {
                    bool exists = await dbContext.ChatGroupMembers
                        .AnyAsync(m => m.ChatGroupId == chatGroupId && m.UserId == userId);

                    if (exists)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "User is already in this group.";
                    }
                    else
                    {
                        ChatGroupMember member = new ChatGroupMember
                        {
                            ChatGroupId = chatGroupId,
                            UserId = userId
                        };

                        await dbContext.ChatGroupMembers.AddAsync(member);
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Member added to group.";
                    }
                }

                return result;
            }
        }
    }
}
