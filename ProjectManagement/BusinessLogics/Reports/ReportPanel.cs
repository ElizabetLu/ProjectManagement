using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.BusinessLogics.Reports
{
    public class ReportPanel
    {
        private readonly ReportService _reportService;

        public ReportPanel(ReportService reportService)
        {
            _reportService = reportService;
        }

        public async Task ViewMyActivityAsync()
        {
            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.DrawHeader("My Activity");
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var logs = await _reportService.GetUserActivityReportAsync(
                    CurrentSession.LoggedInUser.UserId);

                int pageNumber = 1;
                int pageSize = 5;
                bool isRunning = true;

                while (isRunning)
                {
                    ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser.UserUsername}'s Activity");

                    if (logs.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No activity found.");
                        ConsoleUI.PressEnterToGoBack();
                        isRunning = false;
                    }
                    else
                    {
                        int totalPages = (int)Math.Ceiling(logs.Count / (double)pageSize);

                        if (pageNumber < 1)
                        {
                            pageNumber = 1;
                        }

                        if (pageNumber > totalPages)
                        {
                            pageNumber = totalPages;
                        }

                        var pageLogs = logs
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

                        ConsoleUI.Yellow($"  Page {pageNumber} of {totalPages}");
                        Console.WriteLine();

                        foreach (var log in pageLogs)
                        {
                            ConsoleUI.Yellow($"  [{log.ActivityLogCreatedAt:yyyy-MM-dd HH:mm}]  {log.ActivityLogDescription}");
                            Console.WriteLine();
                        }

                        Console.WriteLine();
                        ConsoleUI.DrawLine('─');
                        ConsoleUI.DrawMenuItem("N", "Next Page");
                        ConsoleUI.DrawMenuItem("P", "Previous Page");
                        ConsoleUI.DrawMenuItemExit();

                        string choice = ConsoleUI.Choice().ToUpper();

                        switch (choice)
                        {
                            case "N":
                                {
                                    if (pageNumber < totalPages)
                                    {
                                        pageNumber++;
                                    }
                                    else
                                    {
                                        ConsoleUI.WriteInfo("You are already on the last page.");
                                        ConsoleUI.PressEnterToContinue();
                                    }

                                    break;
                                }
                            case "P":
                                {
                                    if (pageNumber > 1)
                                    {
                                        pageNumber--;
                                    }
                                    else
                                    {
                                        ConsoleUI.WriteInfo("You are already on the first page.");
                                        ConsoleUI.PressEnterToContinue();
                                    }

                                    break;
                                }
                            case "0":
                                {
                                    isRunning = false;
                                    break;
                                }
                            default:
                                {
                                    ConsoleUI.WriteWarning("Invalid option.");
                                    ConsoleUI.PressEnterToContinue();
                                    break;
                                }
                        }
                    }
                }
            }
        }

        public async Task ViewMyTaskSummaryAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Task Summary");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var logs = await _reportService.GetUserActivityReportAsync(
                    CurrentSession.LoggedInUser.UserId);

                var taskLogs = logs.Where(l => l.ActivityLogType == ActivityType.CreateTask).ToList();

                if (taskLogs.Count == 0)
                {
                    ConsoleUI.WriteInfo("No task activity found.");
                }
                else
                {
                    foreach (var log in taskLogs)
                    {
                        ConsoleUI.Yellow($"  [{log.ActivityLogCreatedAt:yyyy-MM-dd HH:mm}]  {log.ActivityLogDescription}");
                        Console.WriteLine();
                    }
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task ViewUsersWithMessagesAsync()
        {
            ConsoleUI.DrawHeader("Users with Messages");

            var results = await _reportService.GetUsersWithMessagesAsync();

            if (results.Count == 0)
            {
                ConsoleUI.WriteInfo("No data found.");
            }
            else
            {
                foreach (var r in results)
                {
                    ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                }
            }

            ConsoleUI.PressEnterToGoBack();
        }

        public async Task ViewProjectsWithTasksAsync()
        {
            ConsoleUI.DrawHeader("Projects with Tasks");

            var results = await _reportService.GetProjectsWithTasksAsync();

            if (results.Count == 0)
            {
                ConsoleUI.WriteInfo("No data found.");
            }
            else
            {
                foreach (var r in results)
                {
                    ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                }
            }

            ConsoleUI.PressEnterToGoBack();
        }

        public async Task ViewCompletedTaskPercentageAsync()
        {
            ConsoleUI.DrawHeader("Completed Task Percentage");

            var results = await _reportService.GetCompletedTaskPercentageAsync();

            if (results.Count == 0)
            {
                ConsoleUI.WriteInfo("No data found.");
            }
            else
            {
                foreach (var r in results)
                {
                    ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                }
            }

            ConsoleUI.PressEnterToGoBack();
        }
    }
}
