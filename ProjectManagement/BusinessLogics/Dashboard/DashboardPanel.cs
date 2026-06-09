using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Dictionaries;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.BusinessLogics.Dashboard
{
    public class DashboardPanel
    {
        private readonly DashboardService _dashboardService;
        private readonly TaskService _taskService;

        public DashboardPanel(DashboardService dashboardService, TaskService taskService)
        {
            _dashboardService = dashboardService;
            _taskService = taskService;
        }

        public async Task ViewDashboardAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Dashboard");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ConsoleUI.ShowLoadingAsync("Loading your dashboard");

                var dashboard = await _dashboardService.GetMyWorkDashboardAsync(CurrentSession.LoggedInUser.UserId);

                ConsoleUI.DrawSectionHeader("                  Projects & Tasks");
                ConsoleUI.DrawTableRow("  Active Projects", dashboard.ActiveProjectsCount.ToString());
                ConsoleUI.DrawTableRow("  Assigned Tasks", dashboard.AssignedTasksCount.ToString());

                ConsoleUI.DrawSectionHeader("                   Task Status");
                ConsoleUI.DrawTableRow("  To Do", dashboard.TodoTasksCount.ToString());
                ConsoleUI.DrawTableRow("  In Progress", dashboard.InProgressTasksCount.ToString());
                ConsoleUI.DrawTableRow("  Done", dashboard.DoneTasksCount.ToString());

                ConsoleUI.DrawSectionHeader("                   Deadlines");
                ConsoleUI.DrawTableRow("  Overdue", dashboard.OverdueTasksCount.ToString());
                ConsoleUI.DrawTableRow("  Due Soon", dashboard.DueSoonTasksCount.ToString());

                ConsoleUI.DrawSectionHeader("                   Messages");
                ConsoleUI.DrawTableRow("  Unread Messages", dashboard.UnreadPrivateMessagesCount.ToString());

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task ViewOverdueTasksAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Overdue Tasks");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var assignedTasks = await _taskService.GetMyAssignedTasksAsync(CurrentSession.LoggedInUser.UserId);

                var overdueTasks = assignedTasks.Where(projectTask =>
                    projectTask.ProjectTaskDeadline.HasValue &&
                    projectTask.ProjectTaskDeadline < DateTime.Now &&
                    projectTask.ProjectTaskStatus != ProjectTaskStatus.Done).ToList();

                if (overdueTasks.Count == 0)
                {
                    ConsoleUI.WriteInfo("No overdue tasks — you are all caught up!");
                }
                else
                {
                    foreach (var projectTask in overdueTasks)
                    {
                        ConsoleUI.Yellow($"  [{projectTask.ProjectTaskId}]  {projectTask.ProjectTaskTitle}  Deadline: {projectTask.ProjectTaskDeadline:yyyy-MM-dd}  Project: {projectTask.Project?.ProjectName ?? "-"}");
                    }
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task ViewTasksDueTodayAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks Due Today");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var assignedTasks = await _taskService.GetMyAssignedTasksAsync(CurrentSession.LoggedInUser.UserId);

                var tasksDueToday = assignedTasks.Where(projectTask =>
                    projectTask.ProjectTaskDeadline.HasValue &&
                    projectTask.ProjectTaskDeadline.Value.Date == DateTime.Today &&
                    projectTask.ProjectTaskStatus != ProjectTaskStatus.Done).ToList();

                if (tasksDueToday.Count == 0)
                {
                    ConsoleUI.WriteInfo("No tasks due today.");
                }
                else
                {
                    foreach (var projectTask in tasksDueToday)
                    {
                        ConsoleUI.Yellow($"  [{projectTask.ProjectTaskId}]  {projectTask.ProjectTaskTitle}  Project: {projectTask.Project?.ProjectName ?? "-"}");
                    }
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task ViewTasksDueThisWeekAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks Due This Week");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var assignedTasks = await _taskService.GetMyAssignedTasksAsync(CurrentSession.LoggedInUser.UserId);

                var tasksDueThisWeek = assignedTasks.Where(projectTask =>
                    projectTask.ProjectTaskDeadline.HasValue &&
                    projectTask.ProjectTaskDeadline >= DateTime.Now &&
                    projectTask.ProjectTaskDeadline <= DateTime.Now.AddDays(7) &&
                    projectTask.ProjectTaskStatus != ProjectTaskStatus.Done).ToList();

                if (tasksDueThisWeek.Count == 0)
                {
                    ConsoleUI.WriteInfo("No tasks due this week.");
                }
                else
                {
                    foreach (var projectTask in tasksDueThisWeek)
                    {
                        ConsoleUI.Yellow($"  [{projectTask.ProjectTaskId}]  {projectTask.ProjectTaskTitle}  Deadline: {projectTask.ProjectTaskDeadline:yyyy-MM-dd}  Project: {projectTask.Project?.ProjectName ?? "-"}");
                    }
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }
    }
}