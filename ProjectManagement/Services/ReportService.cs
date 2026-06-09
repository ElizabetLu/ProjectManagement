using Microsoft.EntityFrameworkCore;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class ReportService
    {
        public async Task<List<ReportResult>> GetUsersWithMessagesAsync()
        {
            using (var dbContext = new AppDbContext())
            {
                List<ReportResult> results = await dbContext.PrivateMessages
                    .Where(m => m.PrivateMessageIsDeleted == false)
                    .GroupBy(m => new { m.SenderId, m.Sender!.UserUsername }) // by sender
                    .Where(g => g.Count() > 0)
                    .OrderByDescending(g => g.Count()) // from highest to lowest
                    .Select(g => new ReportResult
                    {
                        ReportLabel = g.Key.UserUsername,
                        ReportValue = g.Count() + " messages sent"
                    })
                    .ToListAsync();

                return results;
            }
        }

        public async Task<List<ReportResult>> GetProjectsWithTasksAsync()
        {
            using (var dbContext = new AppDbContext())
            {
                List<ReportResult> results = await dbContext.Projects
                    .Where(p => p.ProjectIsDeleted == false)
                    .Select(p => new 
                    {
                        p.ProjectName, 
                        TaskCount = p.ProjectTasks.Count(t => t.ProjectTaskIsDeleted == false)
                    })
                    .Where(p => p.TaskCount > 1)
                    .OrderByDescending(p => p.TaskCount)
                    .Select(p => new ReportResult
                    {
                        ReportLabel = p.ProjectName,
                        ReportValue = p.TaskCount + " tasks"
                    })
                    .ToListAsync();

                return results;
            }
        }

        public async Task<List<ReportResult>> GetCompletedTaskPercentageAsync()
        {
            using (var dbContext = new AppDbContext())
            {
                List<Project> projects = await dbContext.Projects
                    .Include(p => p.ProjectTasks)
                    .Where(p => p.ProjectIsDeleted == false)
                    .ToListAsync();

                List<ReportResult> results = new List<ReportResult>();

                foreach (Project project in projects)
                {
                    List<ProjectTask> tasks = project.ProjectTasks
                        .Where(t => t.ProjectTaskIsDeleted == false)
                        .ToList();

                    int totalTasks = tasks.Count;
                    int completedTasks = tasks.Count(t => t.ProjectTaskStatus == ProjectTaskStatus.Done);
                    decimal completedPercentage = 0;

                    if (totalTasks > 0)
                    {
                        completedPercentage = (decimal)completedTasks / totalTasks * 100;
                    }

                    results.Add(new ReportResult
                    {
                        ReportLabel = project.ProjectName,
                        ReportValue = completedPercentage.ToString("0.00") + "% completed (" + completedTasks + "/" + totalTasks + ")"
                    });
                }

                return results
                    .OrderByDescending(r => r.ReportValue)
                    .ToList();
            }
        }

        public async Task<List<ActivityLog>> GetUserActivityReportAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                List<ActivityLog> activityLogs = await dbContext.ActivityLogs
                    .Include(log => log.User)
                    .Where(log => log.UserId == userId)
                    .OrderByDescending(log => log.ActivityLogCreatedAt)
                    .AsNoTracking() // only read the data
                    .ToListAsync();

                return activityLogs;
            }
        }
    }
}
