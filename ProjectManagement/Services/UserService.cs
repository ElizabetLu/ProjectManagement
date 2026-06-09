using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class UserService
    {
        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public class UserResult : BusinessLogicResultBase
        {
            public User? User { get; set; }
        }

        public async Task<UserResult> GetUserByIdAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                UserResult result = new UserResult();

                User? user = await dbContext.Users
                    .Include(u => u.UserProfile)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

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

        public async Task<List<User>> GetAllUsersPagedAsync(int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.Users
                    .Include(u => u.UserProfile)
                    .Where(u => u.UserRole != UserRole.Admin && u.UserIsBlocked == false)
                    .OrderBy(u => u.UserUsername)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        public async Task<int> GetTotalUserCountAsync()
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.Users.CountAsync();
            }
        }

        public async Task<ActionResult> UpdateProfileAsync(
            int userId, string firstName, string lastName, string bio)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                UserProfile? profile = await dbContext.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

                if (profile == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Profile not found.";
                }
                else
                {
                    profile.UserProfileFirstName = firstName;
                    profile.UserProfileLastName = lastName;
                    profile.UserProfileRole = bio;
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Profile updated successfully.";
                }

                return result;
            }
        }

        public async Task<ActionResult> UpdateUsernameAsync(int userId, string newUsername)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                bool usernameExists = await dbContext.Users
                    .AnyAsync(u => u.UserUsername == newUsername && u.UserId != userId);

                if (usernameExists)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Username already taken.";
                }
                else
                {
                    User? user = await dbContext.Users.FindAsync(userId);

                    if (user == null)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "User not found.";
                    }
                    else
                    {
                        user.UserUsername = newUsername;
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Username updated.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> ChangePasswordAsync(
            int userId, string currentPassword, string newPassword)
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
                else if (user.UserPassword != currentPassword)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Current password is incorrect.";
                }
                else
                {
                    user.UserPassword = newPassword;
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Password changed successfully.";
                }

                return result;
            }
        }

        public async Task<ActionResult> ChangeEmailAsync(int userId, string newEmail)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                bool emailExists = await dbContext.Users.AnyAsync(u => u.UserEmail == newEmail && u.UserId != userId);

                if (emailExists)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Email already in use.";
                }
                else
                {
                    User? user = await dbContext.Users.FindAsync(userId);

                    if (user == null)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "User not found.";
                    }
                    else
                    {
                        user.UserEmail = newEmail;
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Email updated successfully.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> DeleteAccountAsync(int userId, string password)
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
                else if (user.UserPassword != password)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Password is incorrect.";
                }
                else
                {
                    await DeleteUserDataAsync(userId);
                    result.SuccessMessage = "Account deleted successfully.";
                }

                return result;
            }
        }

        public async Task DeleteUserDataAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                List<ActivityLog> logs = await dbContext.ActivityLogs
                    .Where(a => a.UserId == userId).ToListAsync();
                dbContext.ActivityLogs.RemoveRange(logs);

                List<PrivateMessage> privateMessages = await dbContext.PrivateMessages
                    .Where(m => m.SenderId == userId || m.ReceiverId == userId).ToListAsync();
                dbContext.PrivateMessages.RemoveRange(privateMessages);

                List<TaskComment> comments = await dbContext.TaskComments
                    .Where(c => c.UserId == userId).ToListAsync();
                dbContext.TaskComments.RemoveRange(comments);

                List<int> ownedProjectIds = await dbContext.Projects
                    .Where(p => p.OwnerId == userId)
                    .Select(p => p.ProjectId)
                    .ToListAsync();

                if (ownedProjectIds.Count > 0)
                {
                    List<int> projectTaskIds = await dbContext.ProjectTasks
                        .Where(t => ownedProjectIds.Contains(t.ProjectId))
                        .Select(t => t.ProjectTaskId)
                        .ToListAsync();

                    if (projectTaskIds.Count > 0)
                    {
                        List<TaskComment> taskComments = await dbContext.TaskComments
                            .Where(c => projectTaskIds.Contains(c.ProjectTaskId)).ToListAsync();
                        dbContext.TaskComments.RemoveRange(taskComments);

                    }

                    List<ProjectTask> projectTasks = await dbContext.ProjectTasks
                        .Where(t => ownedProjectIds.Contains(t.ProjectId)).ToListAsync();
                    dbContext.ProjectTasks.RemoveRange(projectTasks);

                    List<ProjectNote> projectNotes = await dbContext.ProjectNotes
                        .Where(n => ownedProjectIds.Contains(n.ProjectId)).ToListAsync();
                    dbContext.ProjectNotes.RemoveRange(projectNotes);

                    List<Sprint> sprints = await dbContext.Sprints
                        .Where(s => ownedProjectIds.Contains(s.ProjectId)).ToListAsync();
                    dbContext.Sprints.RemoveRange(sprints);

                    List<int> projectGroupIds = await dbContext.ChatGroups
                        .Where(g => g.ProjectId.HasValue && ownedProjectIds.Contains(g.ProjectId.Value))
                        .Select(g => g.ChatGroupId)
                        .ToListAsync();

                    if (projectGroupIds.Count > 0)
                    {
                        List<GroupMessage> projectGroupMessages = await dbContext.GroupMessages
                            .Where(m => projectGroupIds.Contains(m.ChatGroupId)).ToListAsync();
                        dbContext.GroupMessages.RemoveRange(projectGroupMessages);

                        List<ChatGroupMember> projectGroupMembers = await dbContext.ChatGroupMembers
                            .Where(m => projectGroupIds.Contains(m.ChatGroupId)).ToListAsync();
                        dbContext.ChatGroupMembers.RemoveRange(projectGroupMembers);

                        List<ChatGroup> projectGroups = await dbContext.ChatGroups
                            .Where(g => projectGroupIds.Contains(g.ChatGroupId)).ToListAsync();
                        dbContext.ChatGroups.RemoveRange(projectGroups);
                    }

                    List<ProjectMember> ownedProjectMembers = await dbContext.ProjectMembers
                        .Where(m => ownedProjectIds.Contains(m.ProjectId)).ToListAsync();
                    dbContext.ProjectMembers.RemoveRange(ownedProjectMembers);

                    List<Project> ownedProjects = await dbContext.Projects
                        .Where(p => ownedProjectIds.Contains(p.ProjectId)).ToListAsync();
                    dbContext.Projects.RemoveRange(ownedProjects);
                }

                List<int> ownedGroupIds = await dbContext.ChatGroups
                    .Where(g => g.CreatedByUserId == userId)
                    .Select(g => g.ChatGroupId)
                    .ToListAsync();

                if (ownedGroupIds.Count > 0)
                {
                    List<GroupMessage> ownedGroupMessages = await dbContext.GroupMessages
                        .Where(m => ownedGroupIds.Contains(m.ChatGroupId)).ToListAsync();
                    dbContext.GroupMessages.RemoveRange(ownedGroupMessages);

                    List<ChatGroupMember> ownedGroupMembers = await dbContext.ChatGroupMembers
                        .Where(m => ownedGroupIds.Contains(m.ChatGroupId)).ToListAsync();
                    dbContext.ChatGroupMembers.RemoveRange(ownedGroupMembers);

                    List<ChatGroup> ownedGroups = await dbContext.ChatGroups
                        .Where(g => ownedGroupIds.Contains(g.ChatGroupId)).ToListAsync();
                    dbContext.ChatGroups.RemoveRange(ownedGroups);
                }

                List<GroupMessage> groupMessages = await dbContext.GroupMessages
                    .Where(m => m.SenderId == userId).ToListAsync();
                dbContext.GroupMessages.RemoveRange(groupMessages);

                List<ChatGroupMember> groupMemberships = await dbContext.ChatGroupMembers
                    .Where(m => m.UserId == userId).ToListAsync();
                dbContext.ChatGroupMembers.RemoveRange(groupMemberships);

                List<ProjectMember> projectMemberships = await dbContext.ProjectMembers
                    .Where(m => m.UserId == userId).ToListAsync();
                dbContext.ProjectMembers.RemoveRange(projectMemberships);

                UserProfile? profile = await dbContext.UserProfiles
                    .FirstOrDefaultAsync(p => p.UserId == userId);

                if (profile != null)
                {
                    dbContext.UserProfiles.Remove(profile);
                }

                User? user = await dbContext.Users.FindAsync(userId);

                if (user != null)
                {
                    dbContext.Users.Remove(user);
                }

                await dbContext.SaveChangesAsync();
            }
        }

        public async Task<ActionResult> UpdateUserSettingsJsonAsync(
            int userId, int pollingSeconds)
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
                    user.UserSettingsJson = "{\"pollingSeconds\":" + pollingSeconds + "}";
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Settings updated.";
                }

                return result;
            }
        }

        public async Task<int> GetPollingSecondsForUserAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                User? user = await dbContext.Users.FindAsync(userId);

                int pollingSeconds = 3;

                if (user != null && !string.IsNullOrEmpty(user.UserSettingsJson))
                {
                    string settings = user.UserSettingsJson;
                    string name = "\"pollingSeconds\":";

                    int index = settings.IndexOf(name);

                    if (index >= 0)
                    {
                        string numberText = settings.Substring(index + name.Length);
                        numberText = numberText.Replace("}", string.Empty);
                        numberText = numberText.Replace("\"", string.Empty);
                        numberText = numberText.Trim();

                        bool isNumber = true;

                        for (int i = 0; i < numberText.Length; i++)
                        {
                            if (!char.IsDigit(numberText[i]))
                            {
                                isNumber = false;
                            }
                        }

                        if (isNumber && numberText.Length > 0)
                        {
                            pollingSeconds = Convert.ToInt32(numberText);
                        }
                    }
                }

                return pollingSeconds;
            }
        }
    }
}
