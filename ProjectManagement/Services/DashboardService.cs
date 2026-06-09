using Microsoft.EntityFrameworkCore;
using ProjectManagement.Data;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class DashboardResult
    {
        public int ActiveProjectsCount { get; set; }
        public int AssignedTasksCount { get; set; }
        public int TodoTasksCount { get; set; }
        public int InProgressTasksCount { get; set; }
        public int DoneTasksCount { get; set; }
        public int OverdueTasksCount { get; set; }
        public int DueSoonTasksCount { get; set; }
        public int UnreadPrivateMessagesCount { get; set; }
    }

    public class DashboardService
    {
        public async Task<DashboardResult> GetMyWorkDashboardAsync(int userId)
        {
            using (var dbContext = new AppDbContext())
            {
                DateTime now = DateTime.Now;
                DateTime dueSoonDate = now.AddDays(3);

                DashboardResult result = new DashboardResult();

                result.ActiveProjectsCount = await dbContext.ProjectMembers
                    .CountAsync(pm => pm.UserId == userId && pm.Project!.ProjectIsDeleted == false);

                result.AssignedTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId && t.ProjectTaskIsDeleted == false);

                result.TodoTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId
                        && t.ProjectTaskIsDeleted == false
                        && t.ProjectTaskStatus == ProjectTaskStatus.Todo);

                result.InProgressTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId
                        && t.ProjectTaskIsDeleted == false
                        && t.ProjectTaskStatus == ProjectTaskStatus.InProgress);

                result.DoneTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId
                        && t.ProjectTaskIsDeleted == false
                        && t.ProjectTaskStatus == ProjectTaskStatus.Done);

                result.OverdueTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId
                        && t.ProjectTaskIsDeleted == false
                        && t.ProjectTaskStatus != ProjectTaskStatus.Done
                        && t.ProjectTaskDeadline < now);

                result.DueSoonTasksCount = await dbContext.ProjectTasks
                    .CountAsync(t => t.AssignedUserId == userId
                        && t.ProjectTaskIsDeleted == false
                        && t.ProjectTaskStatus != ProjectTaskStatus.Done
                        && t.ProjectTaskDeadline >= now
                        && t.ProjectTaskDeadline <= dueSoonDate);

                result.UnreadPrivateMessagesCount = await dbContext.PrivateMessages
                    .CountAsync(m => m.ReceiverId == userId
                        && m.PrivateMessageIsRead == false
                        && m.PrivateMessageIsDeleted == false);

                return result;
            }
        }
    }
}
