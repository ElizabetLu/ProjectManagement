using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class ProjectService
    {
        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public async Task<ActionResult> CreateProjectAsync(string name, string description, int ownerId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                UserProfile? profile = await dbContext.UserProfiles
                    .FirstOrDefaultAsync(p => p.UserId == ownerId);

                if (profile == null || string.IsNullOrWhiteSpace(profile.UserProfileRole))
                {
                    result.IsError = true;
                    result.ErrorMessage = "You must have a role set in your profile to create projects.";
                }
                else if (profile.UserProfileRole.Trim().Replace(" ", "").ToLower() != "teamlead")
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only Team Lead users can create projects.";
                }
                else
                {
                    using (var transaction = await dbContext.Database.BeginTransactionAsync())
                    {
                        Project project = new Project
                        {
                            ProjectName = name,
                            ProjectDescription = description,
                            OwnerId = ownerId,
                            ProjectStatus = ProjectStatus.Active,
                            ProjectCreatedAt = DateTime.Now,
                            ProjectIsDeleted = false
                        };

                        await dbContext.Projects.AddAsync(project);
                        await dbContext.SaveChangesAsync();

                        ProjectMember member = new ProjectMember
                        {
                            ProjectId = project.ProjectId,
                            UserId = ownerId,
                            ProjectMemberRole = ProjectMemberRole.TeamLead
                        };

                        ChatGroup chatGroup = new ChatGroup
                        {
                            ChatGroupName = name + " Group",
                            ProjectId = project.ProjectId,
                            CreatedByUserId = ownerId
                        };

                        await dbContext.ProjectMembers.AddAsync(member);
                        await dbContext.ChatGroups.AddAsync(chatGroup);
                        await dbContext.SaveChangesAsync();

                        ChatGroupMember groupMember = new ChatGroupMember
                        {
                            ChatGroupId = chatGroup.ChatGroupId,
                            UserId = ownerId
                        };

                        ActivityLog log = new ActivityLog
                        {
                            UserId = ownerId,
                            ActivityLogType = ActivityType.CreateProject,
                            ActivityLogDescription = "Created project: " + name,
                            ActivityLogCreatedAt = DateTime.Now
                        };

                        await dbContext.ChatGroupMembers.AddAsync(groupMember);
                        await dbContext.ActivityLogs.AddAsync(log);
                        await dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }

                    result.SuccessMessage = $"Project '{name}' created successfully.";
                }

                return result;
            }
        }

        public async Task<List<Project>> GetMyProjectsPagedAsync(int userId, int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.Projects
                    .Include(p => p.Owner)
                    .Where(p => p.ProjectIsDeleted == false)
                    .Where(p => p.OwnerId == userId || p.ProjectMembers.Any(m => m.UserId == userId))
                    .OrderByDescending(p => p.ProjectCreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> AddMemberToProjectAsync(
            int projectId,
            int userId,
            int requestingUserId,
            ProjectMemberRole projectMemberRole)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                Project? project = await dbContext.Projects.FindAsync(projectId);

                if (project == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project not found.";
                }
                else if (project.OwnerId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the project owner can add members.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Members can be added only to active projects.";
                }
                else
                {
                    bool alreadyMember = await dbContext.ProjectMembers
                        .AnyAsync(m => m.ProjectId == projectId && m.UserId == userId);

                    if (alreadyMember)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "User is already a member of this project.";
                    }
                    else
                    {
                        ProjectMember member = new ProjectMember
                        {
                            ProjectId = projectId,
                            UserId = userId,
                            ProjectMemberRole = projectMemberRole
                        };

                        await dbContext.ProjectMembers.AddAsync(member);
                        await dbContext.SaveChangesAsync();

                        result.SuccessMessage = "Member added successfully.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> UpdateProjectStatusAsync(int projectId, ProjectStatus newStatus, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                Project? project = await dbContext.Projects
                    .Include(p => p.ProjectTasks)
                    .Include(p => p.Sprints)
                    .FirstOrDefaultAsync(p => p.ProjectId == projectId && p.ProjectIsDeleted == false);

                if (project == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project not found.";
                }
                else if (project.OwnerId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the Team Lead can change project status.";
                }
                else
                {
                    project.ProjectStatus = newStatus;

                    if (newStatus == ProjectStatus.Completed)
                    {
                        foreach (ProjectTask task in project.ProjectTasks)
                        {
                            if (!task.ProjectTaskIsDeleted)
                            {
                                task.ProjectTaskStatus = ProjectTaskStatus.Done;
                            }
                        }

                        foreach (Sprint sprint in project.Sprints)
                        {
                            sprint.SprintStatus = SprintStatus.Completed;
                        }
                    }
                    else if (newStatus == ProjectStatus.Archived)
                    {
                        foreach (Sprint sprint in project.Sprints)
                        {
                            if (sprint.SprintStatus != SprintStatus.Completed)
                            {
                                sprint.SprintStatus = SprintStatus.Cancelled;
                            }
                        }
                    }

                    ActivityLog log = new ActivityLog
                    {
                        UserId = requestingUserId,
                        ActivityLogType = ActivityType.AdminAction,
                        ActivityLogDescription = "Changed project status to " + newStatus,
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Project status updated.";
                }

                return result;
            }
        }

        public async Task<bool> IsProjectOwnerAsync(int projectId, int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                Project? project = await dbContext.Projects.FindAsync(projectId);
                bool isOwner = project != null && project.OwnerId == userId;
                return isOwner;
            }
        }

        public async Task<List<User>> GetNonMembersAsync(int projectId)
        {
            using (var dbContext = new AppDbContext())
            {
                List<int> memberIds = await dbContext.ProjectMembers
                    .Where(m => m.ProjectId == projectId)
                    .Select(m => m.UserId)
                    .ToListAsync();

                return await dbContext.Users
                    .Include(u => u.UserProfile)
                    .Where(u => memberIds.Contains(u.UserId) == false && u.UserRole != UserRole.Admin)
                    .OrderBy(u => u.UserUsername)
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> RemoveMemberFromProjectAsync(int projectId, int userId, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                Project? project = await dbContext.Projects
                    .FirstOrDefaultAsync(p => p.ProjectId == projectId && p.ProjectIsDeleted == false);

                if (project == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project not found.";
                }
                else if (project.OwnerId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the project owner can remove members.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Members can be removed only from active projects.";
                }
                else if (project.OwnerId == userId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project owner cannot be removed from the project.";
                }
                else
                {
                    ProjectMember? member = await dbContext.ProjectMembers
                        .FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);

                    if (member == null)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "User is not a member of this project.";
                    }
                    else
                    {
                        using (var transaction = await dbContext.Database.BeginTransactionAsync())
                        {
                            List<int> projectGroupIds = await dbContext.ChatGroups
                                .Where(g => g.ProjectId == projectId)
                                .Select(g => g.ChatGroupId)
                                .ToListAsync();

                            List<ChatGroupMember> groupMembers = await dbContext.ChatGroupMembers
                                .Where(m => projectGroupIds.Contains(m.ChatGroupId) && m.UserId == userId)
                                .ToListAsync();

                            List<ProjectTask> assignedTasks = await dbContext.ProjectTasks
                                .Where(t => t.ProjectId == projectId && t.AssignedUserId == userId)
                                .ToListAsync();

                            foreach (ProjectTask task in assignedTasks)
                            {
                                task.AssignedUserId = null;
                            }

                            dbContext.ChatGroupMembers.RemoveRange(groupMembers);
                            dbContext.ProjectMembers.Remove(member);

                            ActivityLog log = new ActivityLog
                            {
                                UserId = requestingUserId,
                                ActivityLogType = ActivityType.AdminAction,
                                ActivityLogDescription = "Removed user " + userId + " from project " + projectId,
                                ActivityLogCreatedAt = DateTime.Now
                            };

                            await dbContext.ActivityLogs.AddAsync(log);
                            await dbContext.SaveChangesAsync();
                            await transaction.CommitAsync();
                        }

                        result.SuccessMessage = "Member removed successfully.";
                    }
                }

                return result;
            }
        }

        public async Task<List<ProjectMember>> GetProjectMembersAsync(int projectId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ProjectMembers
                    .Include(member => member.User)
                    .ThenInclude(user => user.UserProfile)
                    .Where(member => member.ProjectId == projectId)
                    .ToListAsync();
            }
        }
    }
}
