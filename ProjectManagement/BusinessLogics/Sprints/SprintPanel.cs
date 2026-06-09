using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.BusinessLogics.Sprints
{
    public class SprintPanel
    {
        private readonly SprintService _sprintService;
        private readonly ProjectService _projectService;

        public SprintPanel(SprintService sprintService, ProjectService projectService)
        {
            _sprintService = sprintService;
            _projectService = projectService;
        }

        public async Task CreateSprintAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Project Sprints");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(CurrentSession.LoggedInUser.UserId, 1, 100);
                var ownedProjects = projects.Where(project => project.OwnerId == CurrentSession.LoggedInUser.UserId).ToList();

                if (ownedProjects.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects as Team Lead.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();

                    foreach (var project in ownedProjects)
                    {
                        ConsoleUI.Yellow($"  [{project.ProjectId}]  {project.ProjectName}");
                    }

                    string projectIdInput = ConsoleUI.Prompt("Project ID");
                    int projectId = ConsoleUI.ReadInt(projectIdInput);

                    if (!ConsoleUI.IsInt(projectIdInput))
                    {
                        ConsoleUI.WriteError("Invalid project ID.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        string sprintName = ConsoleUI.Prompt("Sprint Name");
                        string sprintGoal = ConsoleUI.Prompt("Sprint Goal (optional)");
                        string startDateInput = ConsoleUI.Prompt("Start Date (yyyy-MM-dd)");
                        DateTime startDate = ConsoleUI.ReadDateTime(startDateInput, DateTime.Now);

                        if (!ConsoleUI.IsDateTime(startDateInput))
                        {
                            ConsoleUI.WriteError("Invalid start date.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            string endDateInput = ConsoleUI.Prompt("End Date (yyyy-MM-dd)");
                            DateTime endDate = ConsoleUI.ReadDateTime(endDateInput, DateTime.Now);

                            if (!ConsoleUI.IsDateTime(endDateInput))
                            {
                                ConsoleUI.WriteError("Invalid end date.");
                                ConsoleUI.PressEnterToGoBack();
                            }
                            else
                            {
                                var result = await _sprintService.CreateSprintAsync(
                                    projectId,
                                    sprintName,
                                    string.IsNullOrWhiteSpace(sprintGoal) ? null : sprintGoal,
                                    startDate,
                                    endDate,
                                    CurrentSession.LoggedInUser.UserId);

                                if (result.IsError)
                                {
                                    ConsoleUI.WriteError(result.ErrorMessage);
                                }
                                else
                                {
                                    ConsoleUI.WriteSuccess(result.SuccessMessage);
                                }

                                ConsoleUI.PressEnterToContinue();
                            }
                        }
                    }
                }
            }
        }

        public async Task ViewProjectSprintsAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Project Sprints");

            string projectIdInput = ConsoleUI.Prompt("Project ID");
            int projectId = ConsoleUI.ReadInt(projectIdInput);

            if (!ConsoleUI.IsInt(projectIdInput))
            {
                ConsoleUI.WriteError("Invalid project ID.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string searchText = string.Empty;
                string sortInput = "1";
                bool isRunning = true;

                while (isRunning)
                {
                    ConsoleUI.DrawHeader("Project Sprints");

                    var allSprints = await _sprintService.GetSprintsByProjectAsync(projectId);
                    var sprints = allSprints.ToList();
                    int totalSprintsCount = sprints.Count;

                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        sprints = sprints.Where(sprint =>
                            sprint.SprintName.ToLower().Contains(searchText.ToLower()) ||
                            (sprint.SprintGoal != null && sprint.SprintGoal.ToLower().Contains(searchText.ToLower()))).ToList();
                    }

                    string sortName = "Start date";

                    switch (sortInput)
                    {
                        case "2":
                            {
                                sprints = sprints.OrderBy(sprint => sprint.SprintEndDate).ToList();
                                sortName = "End date";
                                break;
                            }
                        case "3":
                            {
                                sprints = sprints.OrderBy(sprint => sprint.SprintStatus).ThenBy(sprint => sprint.SprintName).ToList();
                                sortName = "Status";
                                break;
                            }
                        case "4":
                            {
                                sprints = sprints.OrderBy(sprint => sprint.SprintName).ToList();
                                sortName = "Name A-Z";
                                break;
                            }
                        default:
                            {
                                sprints = sprints.OrderBy(sprint => sprint.SprintStartDate).ToList();
                                sortName = "Start date";
                                break;
                            }
                    }

                    if (allSprints.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No sprints found.");
                    }
                    else if (sprints.Count == 0)
                    {
                        ConsoleUI.DrawResultSummary(totalSprintsCount, sprints.Count, searchText);
                        ConsoleUI.WriteInfo("No sprints found by this search.");
                    }
                    else
                    {
                        ConsoleUI.DrawResultSummary(totalSprintsCount, sprints.Count, searchText);

                        foreach (var sprint in sprints)
                        {
                            string sprintStatus = sprint.SprintStatus.ToString();
                            ConsoleUI.Yellow($"  [{sprint.SprintId}]  {sprint.SprintName}  [{sprintStatus}]  {sprint.SprintStartDate:yyyy-MM-dd} -> {sprint.SprintEndDate:yyyy-MM-dd}");
                        }
                    }

                    ConsoleUI.DrawListActionMenu(searchText, sortName);
                    string choice = ConsoleUI.Choice();

                    switch (choice)
                    {
                        case "1":
                            {
                                searchText = ConsoleUI.Prompt("Search by sprint name or goal");
                                break;
                            }
                        case "2":
                            {
                                ConsoleUI.DrawHeader("Sort Sprints");
                                ConsoleUI.DrawMenuItem("1", "Start date");
                                ConsoleUI.DrawMenuItem("2", "End date");
                                ConsoleUI.DrawMenuItem("3", "Status");
                                ConsoleUI.DrawMenuItem("4", "Name A-Z");
                                sortInput = ConsoleUI.Choice();
                                break;
                            }
                        case "3":
                            {
                                searchText = string.Empty;
                                break;
                            }
                        case "4":
                            {
                                sortInput = "1";
                                break;
                            }
                        case "0":
                            {
                                isRunning = false;
                                break;
                            }
                    }
                }
            }
        }

        public async Task ViewSprintProgressAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Project Sprints Progress");

            string sprintIdInput = ConsoleUI.Prompt("Sprint ID");
            int sprintId = ConsoleUI.ReadInt(sprintIdInput);

            if (!ConsoleUI.IsInt(sprintIdInput))
            {
                ConsoleUI.WriteError("Invalid sprint ID.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var sprintProgress = await _sprintService.GetSprintProgressAsync(sprintId);

                if (sprintProgress == null)
                {
                    ConsoleUI.WriteInfo("Sprint not found.");
                }
                else
                {
                    ConsoleUI.Yellow($"  Sprint:      {sprintProgress.SprintName}");
                    ConsoleUI.Yellow($"  Total Tasks: {sprintProgress.TotalTasks}");
                    ConsoleUI.Yellow($"  Completed:   {sprintProgress.CompletedTasks}");
                    ConsoleUI.Yellow($"  Progress:    {sprintProgress.CompletedPercentage:F1}%");
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task ChangeSprintStatusAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Sprint Status");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string sprintIdInput = ConsoleUI.Prompt("Sprint ID");
                int sprintId = ConsoleUI.ReadInt(sprintIdInput);

                if (!ConsoleUI.IsInt(sprintIdInput))
                {
                    ConsoleUI.WriteError("Invalid sprint ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    Console.WriteLine();
                    ConsoleUI.Yellow("  Statuses:");
                    ConsoleUI.Yellow("  [1] Planned");
                    ConsoleUI.Yellow("  [2] Active");
                    ConsoleUI.Yellow("  [3] Completed");
                    ConsoleUI.Yellow("  [4] Cancelled");

                    string sprintStatusInput = ConsoleUI.Prompt("New Status");
                    int sprintStatus = ConsoleUI.ReadInt(sprintStatusInput);

                    if (!ConsoleUI.IsInt(sprintStatusInput) || sprintStatus < 1 || sprintStatus > 4)
                    {
                        ConsoleUI.WriteError("Invalid sprint status.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var result = await _sprintService.UpdateSprintStatusAsync(sprintId, sprintStatus, CurrentSession.LoggedInUser.UserId);

                        if (result.IsError)
                        {
                            ConsoleUI.WriteError(result.ErrorMessage);
                        }
                        else
                        {
                            ConsoleUI.WriteSuccess(result.SuccessMessage);
                        }

                        ConsoleUI.PressEnterToContinue();
                    }
                }
            }
        }
    }
}
