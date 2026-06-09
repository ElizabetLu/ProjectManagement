using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class SprintService
    {
        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
            public int NewId { get; set; }
        }

        public class SprintProgressResult
        {
            public int SprintId { get; set; }
            public string SprintName { get; set; } = string.Empty;
            public int TotalTasks { get; set; }
            public int CompletedTasks { get; set; }
            public decimal CompletedPercentage { get; set; }
        }

        public async Task<ActionResult> CreateSprintAsync(int projectId, string name, string? goal, 
            DateTime startDate, DateTime endDate, int requestingUserId)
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
                    result.ErrorMessage = "Only the Team Lead can create sprints.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Sprints can be created only in active projects.";
                }
                else if (endDate <= startDate)
                {
                    result.IsError = true;
                    result.ErrorMessage = "End date must be after start date.";
                }
                else
                {
                    Sprint sprint = new Sprint
                    {
                        ProjectId = projectId,
                        SprintName = name,
                        SprintGoal = goal,
                        SprintStartDate = startDate,
                        SprintEndDate = endDate,
                        SprintStatus = SprintStatus.Planned
                    };

                    await dbContext.Sprints.AddAsync(sprint);
                    await dbContext.SaveChangesAsync();

                    result.NewId = sprint.SprintId;
                    result.SuccessMessage = $"Sprint '{name}' created.";
                }

                return result;
            }
        }

        public async Task<List<Sprint>> GetSprintsByProjectAsync(int projectId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.Sprints
                    .FromSqlRaw("EXEC sp_GetSprintsByProject {0}", projectId)
                    .AsNoTracking()
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> AddTaskToSprintAsync(int taskId, int sprintId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectTask? task = await dbContext.ProjectTasks
                    .Include(t => t.Project)
                    .FirstOrDefaultAsync(t => t.ProjectTaskId == taskId && t.ProjectTaskIsDeleted == false);
                Sprint? sprint = await dbContext.Sprints.FindAsync(sprintId);

                if (task == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task not found.";
                }
                else if (sprint == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Sprint not found.";
                }
                else if (task.Project == null || task.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Tasks can be added to sprints only in active projects.";
                }
                else if (task.ProjectId != sprint.ProjectId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Task and sprint must belong to the same project.";
                }
                else if (sprint.SprintStatus == SprintStatus.Completed || sprint.SprintStatus == SprintStatus.Cancelled)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Cannot add tasks to completed or cancelled sprints.";
                }
                else
                {
                    task.SprintId = sprintId;
                    sprint.SprintStatus = SprintStatus.Active;
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Task added to sprint.";
                }

                return result;
            }
        }

        public async Task<ActionResult> UpdateSprintStatusAsync(int sprintId, int newStatus, int requestingUserId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                Sprint? sprint = await dbContext.Sprints
                    .Include(s => s.Project)
                    .Include(s => s.ProjectTasks)
                    .FirstOrDefaultAsync(s => s.SprintId == sprintId);

                if (sprint == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Sprint not found.";
                }
                else if (newStatus < 1 || newStatus > 4)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Invalid sprint status.";
                }
                else if (sprint.Project == null || sprint.Project.OwnerId != requestingUserId)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Only the Team Lead can change sprint status.";
                }
                else if (sprint.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Sprint status can be changed only in active projects.";
                }
                else
                {
                    SprintStatus status = (SprintStatus)newStatus;
                    sprint.SprintStatus = status;

                    if (status == SprintStatus.Completed)
                    {
                        foreach (ProjectTask task in sprint.ProjectTasks)
                        {
                            if (!task.ProjectTaskIsDeleted)
                            {
                                task.ProjectTaskStatus = ProjectTaskStatus.Done;
                            }
                        }

                        await CompleteProjectIfAllTasksDoneAsync(dbContext, sprint.ProjectId);
                    }
                    else if (status == SprintStatus.Cancelled)
                    {
                        foreach (ProjectTask task in sprint.ProjectTasks)
                        {
                            if (!task.ProjectTaskIsDeleted)
                            {
                                task.SprintId = null;
                            }
                        }
                    }

                    ActivityLog log = new ActivityLog
                    {
                        UserId = requestingUserId,
                        ActivityLogType = ActivityType.AdminAction,
                        ActivityLogDescription = "Changed sprint status to " + status,
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Sprint status updated.";
                }

                return result;
            }
        }

        public async Task<SprintProgressResult?> GetSprintProgressAsync(int sprintId)
        {
            using (var dbContext = new AppDbContext())
            {
                Sprint? sprint = await dbContext.Sprints
                    .Include(s => s.ProjectTasks)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.SprintId == sprintId);

                SprintProgressResult? result = null;

                if (sprint != null)
                {
                    List<ProjectTask> tasks = sprint.ProjectTasks
                        .Where(t => t.ProjectTaskIsDeleted == false)
                        .ToList();

                    int totalTasks = tasks.Count;
                    int completedTasks = tasks.Count(t => t.ProjectTaskStatus == ProjectTaskStatus.Done);
                    decimal completedPercentage = 0;

                    if (totalTasks > 0)
                    {
                        completedPercentage = (decimal)completedTasks / totalTasks * 100;
                    }

                    result = new SprintProgressResult
                    {
                        SprintId = sprint.SprintId,
                        SprintName = sprint.SprintName,
                        TotalTasks = totalTasks,
                        CompletedTasks = completedTasks,
                        CompletedPercentage = completedPercentage
                    };
                }

                return result;
            }
        }

        private async Task CompleteProjectIfAllTasksDoneAsync(AppDbContext dbContext, int projectId)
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
        }
    }
}
