using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class AdminService
    {
        private readonly UserService _userService;

        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public AdminService(UserService userService)
        {
            _userService = userService;
        }

     
        public async Task<ActionResult> BlockUserAsync(int userId, int adminUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                User? user = await dbContext.Users.FindAsync(userId);

                if (user == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "User not found.";
                }
                else if (user.UserRole == UserRole.Admin)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Cannot block an admin.";
                }
                else
                {
                    user.UserIsBlocked = true;
                    await AddLogAsync(dbContext, adminUserId, ActivityType.AdminAction, "Admin blocked user ID: " + userId);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = $"User '{user.UserUsername}' has been blocked.";
                }

                return result;
            }
        }

  

        public async Task<ActionResult> UnblockUserAsync(int userId, int adminUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                User? user = await dbContext.Users.FindAsync(userId);

                if (user == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "User not found.";
                }
                else
                {
                    user.UserIsBlocked = false;
                    await AddLogAsync(dbContext, adminUserId, ActivityType.AdminAction, "Admin unblocked user ID: " + userId);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = $"User '{user.UserUsername}' has been unblocked.";
                }

                return result;
            }
        }

  

        public async Task<ActionResult> DeleteUserAsync(int userId, int adminUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                User? user = await dbContext.Users.FindAsync(userId);

                if (user == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "User not found.";
                }
                else if (userId == adminUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "You cannot delete your own admin account.";
                }
                else
                {
                    string deletedUsername = user.UserUsername;
                    await _userService.DeleteUserDataAsync(userId);
                    await AddAdminLogAsync(adminUserId, "Admin deleted user: " + deletedUsername);
                    result.SuccessMessage = $"User '{deletedUsername}' and all their data deleted.";
                }

                return result;
            }
        }


        public async Task<ActionResult> DeleteAllUsersAsync(int adminUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                List<User> users = await dbContext.Users.Where(u => u.UserRole != UserRole.Admin).ToListAsync();

                if (users.Count == 0)
                {
                    result.IsError = true;
                    result.ErrorMessage = "No non-admin users to delete.";
                }
                else
                {
                    foreach (User user in users)
                    {
                        await DeleteUserAsync(user.UserId, adminUserId);
                    }

                    await AddAdminLogAsync(adminUserId, "Admin deleted all non-admin users");
                    result.SuccessMessage = users.Count + " users and all their data deleted.";
                }

                return result;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.Users
                    .Include(u => u.UserProfile)
                    .OrderBy(u => u.UserUsername)
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> DeleteGroupMessageAsync(int messageId, int adminUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                GroupMessage? message = await dbContext.GroupMessages.FindAsync(messageId);

                if (message == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Message not found.";
                }
                else
                {
                    message.GroupMessageIsDeleted = true;
                    await AddLogAsync(dbContext, adminUserId, ActivityType.SendMessage, "Deleted group message " + messageId);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Message deleted.";
                }

                return result;
            }
        }

        public async Task<List<ActivityLog>> GetActivityLogsPagedAsync(
            int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ActivityLogs
                    .Include(a => a.User)
                    .OrderByDescending(a => a.ActivityLogCreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        private async Task AddAdminLogAsync(int adminUserId, string text)
        {
            using (var dbContext = new AppDbContext())
            {
                await AddLogAsync(dbContext, adminUserId, ActivityType.AdminAction, text);
                await dbContext.SaveChangesAsync();
            }
        }

        private async Task AddLogAsync(AppDbContext dbContext, int userId, ActivityType type, string text)
        {
            ActivityLog log = new ActivityLog
            {
                UserId = userId,
                ActivityLogType = type,
                ActivityLogDescription = text,
                ActivityLogCreatedAt = DateTime.Now
            };

            await dbContext.ActivityLogs.AddAsync(log);
        }
    }
}
