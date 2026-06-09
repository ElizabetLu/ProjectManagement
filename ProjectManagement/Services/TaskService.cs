using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class TaskService
    {
        private readonly ProjectService _projectService;

        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public TaskService(ProjectService projectService)
        {
            _projectService = projectService;
        }

        public async Task<List<ProjectTask>> GetTasksByProjectPagedAsync(int projectId, int pageNumber, int pageSize)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ProjectTasks
                    .Include(t => t.AssignedUser)
                    .Include(t => t.Sprint)
                    .Where(t => t.ProjectId == projectId && t.ProjectTaskIsDeleted == false)
                    .OrderByDescending(t => t.ProjectTaskCreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
        }

        public async Task<List<ProjectTask>> GetMyAssignedTasksAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .Where(t => t.AssignedUserId == userId && t.ProjectTaskIsDeleted == false)
                    .Where(t => dbContext.ProjectMembers.Any(pm => pm.ProjectId == t.ProjectId && pm.UserId == userId))
                    .OrderBy(t => t.ProjectTaskDeadline)
                    .ToListAsync();
            }
        }

        public async Task<int> GetTotalTaskCountForProjectAsync(int projectId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ProjectTasks
                    .Where(t => t.ProjectId == projectId && t.ProjectTaskIsDeleted == false)
                    .CountAsync();
            }
        }

        public async Task<ActionResult> CreateTaskAsync(int projectId, int? assignedUserId, string title, string description,
            int priority, DateTime? deadline, int changedByUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                Project? project = await dbContext.Projects.FirstOrDefaultAsync(p => p.ProjectId == projectId && p.ProjectIsDeleted == false);

                if (project == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project not found.";
                }
                else if (project.OwnerId != changedByUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the project owner (team lead) can create tasks.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Tasks can be created only in active projects.";
                }
                else
                {
                    ProjectTask task = new ProjectTask
                    {
                        ProjectId = projectId,
                        AssignedUserId = assignedUserId,
                        ProjectTaskTitle = title,
                        ProjectTaskDescription = description,
                        ProjectTaskStatus = ProjectTaskStatus.Todo,
                        ProjectTaskPriority = (ProjectTaskPriority)priority,
                        ProjectTaskDeadline = deadline,
                        ProjectTaskCreatedAt = DateTime.Now,
                        ProjectTaskIsDeleted = false
                    };

                    ActivityLog log = new ActivityLog
                    {
                        UserId = changedByUserId,
                        ActivityLogType = ActivityType.CreateTask,
                        ActivityLogDescription = "Created task: " + title,
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.ProjectTasks.AddAsync(task);
                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Task created successfully.";
                }

                return result;
            }
        }

        public async Task<ActionResult> EditTaskAsync(int taskId, string title, string description, int priority, 
            DateTime? deadline, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectTask? task = await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .FirstOrDefaultAsync(t => t.ProjectTaskId == taskId);

                if (task == null || task.ProjectTaskIsDeleted)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task not found.";
                }
                else if (task.Project == null || task.Project.OwnerId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the project owner (team lead) can edit tasks.";
                }
                else if (task.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Tasks can be edited only in active projects.";
                }
                else
                {
                    task.ProjectTaskTitle = title;
                    task.ProjectTaskDescription = description;
                    task.ProjectTaskPriority = (ProjectTaskPriority)priority;
                    task.ProjectTaskDeadline = deadline;

                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Task updated successfully.";
                }

                return result;
            }
        }

        public async Task<ActionResult> DeleteTaskAsync(int taskId, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectTask? task = await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .FirstOrDefaultAsync(t => t.ProjectTaskId == taskId);

                if (task == null || task.ProjectTaskIsDeleted)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task not found.";
                }
                else
                {
                    bool isOwner = await _projectService.IsProjectOwnerAsync(task.ProjectId, requestingUserId);

                    if (!isOwner)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Only the project owner (team lead) can delete tasks.";
                    }
                    else if (task.Project == null || task.Project.ProjectStatus != ProjectStatus.Active)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Tasks can be deleted only in active projects.";
                    }
                    else
                    {
                        task.ProjectTaskIsDeleted = true;
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Task deleted successfully.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> UpdateTaskStatusAsync(
            int taskId, int newStatus, int changedByUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectTask? task = await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .Include(t => t.Sprint)
                    .FirstOrDefaultAsync(t => t.ProjectTaskId == taskId);

                if (task == null || task.ProjectTaskIsDeleted)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task not found.";
                }
                else if (newStatus < 1 || newStatus > 3)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Invalid status.";
                }
                else if (task.Project == null || task.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task status can be changed only in active projects.";
                }
                else
                {
                    bool isProjectMember = await dbContext.ProjectMembers
                        .AnyAsync(pm => pm.ProjectId == task.ProjectId && pm.UserId == changedByUserId);

                    if (!isProjectMember)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Only project members can update task status.";
                    }
                    else
                    {
                        ProjectTaskStatus oldStatus = task.ProjectTaskStatus;
                        task.ProjectTaskStatus = (ProjectTaskStatus)newStatus;

                        await UpdateSprintStatusAfterTaskChangeAsync(dbContext, task.ProjectId, task.SprintId);
                        await UpdateProjectStatusAfterTaskChangeAsync(dbContext, task.ProjectId);

                        ActivityLog log = new ActivityLog
                        {
                            UserId = changedByUserId,
                            ActivityLogType = ActivityType.CreateTask,
                            ActivityLogDescription = "Changed task status from " + oldStatus + " to " + (ProjectTaskStatus)newStatus,
                            ActivityLogCreatedAt = DateTime.Now
                        };

                        await dbContext.ActivityLogs.AddAsync(log);
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Task status updated.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> MarkAllProjectTasksDoneAsync(int projectId, int requestingUserId)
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
                    result.ErrorMessage = "Only the project owner (team lead) can mark all tasks as done.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Tasks can be changed only in active projects.";
                }
                else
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

                    project.ProjectStatus = ProjectStatus.Completed;

                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "All project tasks marked as done. Project and sprints were completed.";
                }

                return result;
            }
        }

        public async Task<ActionResult> AddTaskCommentAsync(int taskId, int userId, string text)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectTask? task = await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .FirstOrDefaultAsync(t => t.ProjectTaskId == taskId);

                if (task == null || task.ProjectTaskIsDeleted)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task not found.";
                }
                else
                {
                    bool isProjectMember = await dbContext.ProjectMembers
                        .AnyAsync(pm => pm.ProjectId == task.ProjectId && pm.UserId == userId);

                    if (!isProjectMember)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Only project members can add comments.";
                    }
                    else if (task.Project == null || task.Project.ProjectStatus != ProjectStatus.Active)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Comments can be added only in active projects.";
                    }
                    else
                    {
                        TaskComment comment = new TaskComment
                        {
                            ProjectTaskId = taskId,
                            UserId = userId,
                            TaskCommentText = text,
                            TaskCommentCreatedAt = DateTime.Now,
                            TaskCommentIsDeleted = false
                        };

                        await dbContext.TaskComments.AddAsync(comment);
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Comment added.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> EditTaskCommentAsync(int commentId, int userId, string text)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                TaskComment? comment = await dbContext.TaskComments
                    .Include(c => c.ProjectTask)
                    .ThenInclude(t => t.Project)
                    .FirstOrDefaultAsync(c => c.TaskCommentId == commentId);

                if (comment == null || comment.TaskCommentIsDeleted || comment.ProjectTask == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Comment not found.";
                }
                else if (comment.UserId != userId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "You can edit only your own comments.";
                }
                else
                {
                    bool isProjectMember = await dbContext.ProjectMembers
                        .AnyAsync(pm => pm.ProjectId == comment.ProjectTask.ProjectId && pm.UserId == userId);

                    if (!isProjectMember)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Only current project members can edit comments.";
                    }
                    else if (comment.ProjectTask.Project == null || comment.ProjectTask.Project.ProjectStatus != ProjectStatus.Active)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Comments can be edited only in active projects.";
                    }
                    else
                    {
                        comment.TaskCommentText = text;
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Comment updated.";
                    }
                }

                return result;
            }
        }

        public async Task<ActionResult> DeleteTaskCommentAsync(int commentId, int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                TaskComment? comment = await dbContext.TaskComments
                    .Include(c => c.ProjectTask)
                    .ThenInclude(t => t.Project)
                    .FirstOrDefaultAsync(c => c.TaskCommentId == commentId);

                if (comment == null || comment.TaskCommentIsDeleted || comment.ProjectTask == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Comment not found.";
                }
                else if (comment.UserId != userId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "You can delete only your own comments.";
                }
                else
                {
                    bool isProjectMember = await dbContext.ProjectMembers
                        .AnyAsync(pm => pm.ProjectId == comment.ProjectTask.ProjectId && pm.UserId == userId);

                    if (!isProjectMember)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Only current project members can delete comments.";
                    }
                    else if (comment.ProjectTask.Project == null || comment.ProjectTask.Project.ProjectStatus != ProjectStatus.Active)
                    {
                        result.IsError = true;
                        result.ErrorMessage = "Comments can be deleted only in active projects.";
                    }
                    else
                    {
                        comment.TaskCommentIsDeleted = true;
                        await dbContext.SaveChangesAsync();
                        result.SuccessMessage = "Comment deleted.";
                    }
                }

                return result;
            }
        }

        public async Task<List<TaskComment>> GetTaskCommentsAsync(int taskId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.TaskComments
                    .Include(c => c.User)
                    .Where(c => c.ProjectTaskId == taskId && c.TaskCommentIsDeleted == false)
                    .OrderBy(c => c.TaskCommentCreatedAt)
                    .ToListAsync();
            }
        }

        private async Task UpdateSprintStatusAfterTaskChangeAsync(AppDbContext dbContext, int projectId, int? sprintId)
        {
            if (sprintId != null)
            {
                Sprint? sprint = await dbContext.Sprints
                    .Include(sprintRecord => sprintRecord.ProjectTasks)
                    .FirstOrDefaultAsync(sprintRecord => sprintRecord.SprintId == sprintId && sprintRecord.ProjectId == projectId);

                if (sprint != null && sprint.SprintStatus != SprintStatus.Cancelled)
                {
                    List<ProjectTask> tasks = sprint.ProjectTasks
                        .Where(task => !task.ProjectTaskIsDeleted)
                        .ToList();

                    if (tasks.Count == 0)
                    {
                        sprint.SprintStatus = SprintStatus.Planned;
                    }
                    else if (tasks.All(task => task.ProjectTaskStatus == ProjectTaskStatus.Done))
                    {
                        sprint.SprintStatus = SprintStatus.Completed;
                    }
                    else if (tasks.Any(task => task.ProjectTaskStatus == ProjectTaskStatus.InProgress))
                    {
                        sprint.SprintStatus = SprintStatus.Active;
                    }
                    else
                    {
                        sprint.SprintStatus = SprintStatus.Planned;
                    }
                }
            }
        }

        private async Task UpdateProjectStatusAfterTaskChangeAsync(AppDbContext dbContext, int projectId)
        {
            Project? project = await dbContext.Projects
                .Include(p => p.ProjectTasks)
                .Include(p => p.Sprints)
                .FirstOrDefaultAsync(p => p.ProjectId == projectId && p.ProjectIsDeleted == false);

            if (project != null && project.ProjectStatus != ProjectStatus.Archived)
            {
                List<ProjectTask> tasks = project.ProjectTasks
                    .Where(task => !task.ProjectTaskIsDeleted)
                    .ToList();

                if (tasks.Count > 0 && tasks.All(task => task.ProjectTaskStatus == ProjectTaskStatus.Done))
                {
                    project.ProjectStatus = ProjectStatus.Completed;

                    foreach (Sprint sprint in project.Sprints)
                    {
                        if (sprint.SprintStatus != SprintStatus.Cancelled)
                        {
                            sprint.SprintStatus = SprintStatus.Completed;
                        }
                    }
                }
            }
            else
            {
                project.ProjectStatus = ProjectStatus.Active;
            }
        }
    }
}
