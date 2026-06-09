using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.BusinessLogics.Tasks
{
    public class TaskPanel
    {
        private readonly TaskService _taskService;
        private readonly ProjectService _projectService;

        private const int PageSize = 5;

        public TaskPanel(TaskService taskService, ProjectService projectService)
        {
            _taskService = taskService;
            _projectService = projectService;
        }

        private async Task ShowOwnedProjectsAsync()
        {
            var projects = await _projectService.GetMyProjectsPagedAsync(
                CurrentSession.LoggedInUser!.UserId, 1, 100);

            var owned = projects.Where(p => p.OwnerId == CurrentSession.LoggedInUser!.UserId).ToList();

            if (owned.Count > 0)
            {
                ConsoleUI.Yellow("  Your Projects (as Team Lead):");
                Console.WriteLine();
                foreach (var p in owned)
                {
                    ConsoleUI.Yellow($"  [{p.ProjectId}]  {p.ProjectName}");
                }
                Console.WriteLine();
            }
        }

        private async Task ShowMyAssignedTasksAsync()
        {
            var tasks = await _taskService.GetMyAssignedTasksAsync(CurrentSession.LoggedInUser!.UserId);

            if (tasks.Count > 0)
            {
                ConsoleUI.Yellow("  Your Assigned Tasks:");
                Console.WriteLine();
                foreach (var t in tasks)
                {
                    string status = GetStatusText(t.ProjectTaskStatus);
                    ConsoleUI.Yellow($"  [{t.ProjectTaskId}]  {t.ProjectTaskTitle}  [{status}]  Project: {t.Project?.ProjectName ?? "-"}");
                }
                Console.WriteLine();
            }
            else
            {
                ConsoleUI.Yellow("  No tasks assigned to you.");
                Console.WriteLine();
            }
        }

        private async Task ShowAllProjectTasksAsync(int projectId)
        {
            var tasks = await _taskService.GetTasksByProjectPagedAsync(projectId, 1, 100);

            if (tasks.Count > 0)
            {
                ConsoleUI.Yellow("  All Project Tasks:");
                Console.WriteLine();
                foreach (var t in tasks)
                {
                    string status = GetStatusText(t.ProjectTaskStatus);
                    ConsoleUI.Yellow($"  [{t.ProjectTaskId}]  {t.ProjectTaskTitle}  [{status}]  Assigned: {t.AssignedUser?.UserUsername ?? "none"}");
                }
                Console.WriteLine();
            }
        }

        public async Task ViewProjectTasksAsync()
        {
            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.DrawHeader("Tasks");
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                var ownedProjects = projects
                    .Where(project => project.OwnerId == CurrentSession.LoggedInUser.UserId)
                    .ToList();

                if (ownedProjects.Count > 0)
                {
                    ConsoleUI.DrawHeader("Select Project");

                    ConsoleUI.Yellow("  Your Projects (as Team Lead):");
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
                        bool isOwner = await _projectService.IsProjectOwnerAsync(
                            projectId, CurrentSession.LoggedInUser.UserId);

                        if (!isOwner)
                        {
                            ConsoleUI.WriteError("You are not the owner of this project.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            await ShowProjectTasksListAsync(projectId);
                        }
                    }
                }
                else
                {
                    await ShowMyTasksListAsync();
                }
            }
        }

        private async Task ShowProjectTasksListAsync(int projectId)
        {
            string searchText = string.Empty;
            string sortInput = "1";
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"Tasks - Project {projectId}");

                var allTasks = await _taskService.GetTasksByProjectPagedAsync(projectId, 1, 1000);
                var projectTasks = allTasks.ToList();

                int totalTasksCount = projectTasks.Count;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    projectTasks = projectTasks.Where(projectTask =>
                        projectTask.ProjectTaskTitle.ToLower().Contains(searchText.ToLower()) ||
                        (projectTask.AssignedUser != null &&
                         projectTask.AssignedUser.UserUsername.ToLower().Contains(searchText.ToLower()))).ToList();
                }

                string sortName = "Deadline nearest";

                switch (sortInput)
                {
                    case "2":
                        {
                            projectTasks = projectTasks
                                .OrderByDescending(projectTask => projectTask.ProjectTaskPriority)
                                .ToList();

                            sortName = "Priority high first";
                            break;
                        }
                    case "3":
                        {
                            projectTasks = projectTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskStatus)
                                .ThenBy(projectTask => projectTask.ProjectTaskTitle)
                                .ToList();

                            sortName = "Status";
                            break;
                        }
                    case "4":
                        {
                            projectTasks = projectTasks
                                .OrderBy(projectTask => projectTask.AssignedUser?.UserUsername)
                                .ToList();

                            sortName = "Assigned user A-Z";
                            break;
                        }
                    case "5":
                        {
                            projectTasks = projectTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskTitle)
                                .ToList();

                            sortName = "Title A-Z";
                            break;
                        }
                    default:
                        {
                            projectTasks = projectTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskDeadline)
                                .ToList();

                            sortName = "Deadline nearest";
                            break;
                        }
                }

                if (allTasks.Count == 0)
                {
                    ConsoleUI.WriteInfo("No tasks found.");
                }
                else if (projectTasks.Count == 0)
                {
                    ConsoleUI.DrawResultSummary(totalTasksCount, projectTasks.Count, searchText);
                    ConsoleUI.WriteInfo("No tasks found by this search.");
                }
                else
                {
                    ConsoleUI.DrawResultSummary(totalTasksCount, projectTasks.Count, searchText);

                    foreach (var projectTask in projectTasks)
                    {
                        string status = GetStatusText(projectTask.ProjectTaskStatus);
                        string priority = GetPriorityText(projectTask.ProjectTaskPriority);
                        string deadline = "-";

                        if (projectTask.ProjectTaskDeadline.HasValue)
                        {
                            deadline = projectTask.ProjectTaskDeadline.Value.ToString("yyyy-MM-dd");
                        }

                        ConsoleUI.Yellow($"  [{projectTask.ProjectTaskId}]  {projectTask.ProjectTaskTitle}");
                        ConsoleUI.Yellow($"        Status: {status}  Priority: {priority}  Assigned: {projectTask.AssignedUser?.UserUsername ?? "none"}  Deadline: {deadline}");
                        Console.WriteLine();
                    }
                }

                ConsoleUI.DrawListActionMenu(searchText, sortName);

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            searchText = ConsoleUI.Prompt("Search by task title or assigned user");
                            break;
                        }
                    case "2":
                        {
                            ConsoleUI.DrawHeader("Sort Tasks");
                            ConsoleUI.DrawMenuItem("1", "Deadline nearest");
                            ConsoleUI.DrawMenuItem("2", "Priority high first");
                            ConsoleUI.DrawMenuItem("3", "Status");
                            ConsoleUI.DrawMenuItem("4", "Assigned user A-Z");
                            ConsoleUI.DrawMenuItem("5", "Title A-Z");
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

        private async Task ShowMyTasksListAsync()
        {
            string searchText = string.Empty;
            string sortInput = "1";
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser!.UserUsername}'s Tasks");

                var allMyTasks = await _taskService.GetMyAssignedTasksAsync(
                    CurrentSession.LoggedInUser.UserId);

                var myTasks = allMyTasks.ToList();

                int totalMyTasksCount = myTasks.Count;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    myTasks = myTasks.Where(projectTask =>
                        projectTask.ProjectTaskTitle.ToLower().Contains(searchText.ToLower()) ||
                        (projectTask.Project != null &&
                         projectTask.Project.ProjectName.ToLower().Contains(searchText.ToLower()))).ToList();
                }

                string sortName = "Deadline nearest";

                switch (sortInput)
                {
                    case "2":
                        {
                            myTasks = myTasks
                                .OrderByDescending(projectTask => projectTask.ProjectTaskPriority)
                                .ToList();

                            sortName = "Priority high first";
                            break;
                        }
                    case "3":
                        {
                            myTasks = myTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskStatus)
                                .ThenBy(projectTask => projectTask.ProjectTaskTitle)
                                .ToList();

                            sortName = "Status";
                            break;
                        }
                    case "4":
                        {
                            myTasks = myTasks
                                .OrderBy(projectTask => projectTask.Project?.ProjectName)
                                .ToList();

                            sortName = "Project A-Z";
                            break;
                        }
                    case "5":
                        {
                            myTasks = myTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskTitle)
                                .ToList();

                            sortName = "Title A-Z";
                            break;
                        }
                    default:
                        {
                            myTasks = myTasks
                                .OrderBy(projectTask => projectTask.ProjectTaskDeadline)
                                .ToList();

                            sortName = "Deadline nearest";
                            break;
                        }
                }

                if (allMyTasks.Count == 0)
                {
                    ConsoleUI.WriteInfo("No tasks assigned to you.");
                }
                else if (myTasks.Count == 0)
                {
                    ConsoleUI.DrawResultSummary(totalMyTasksCount, myTasks.Count, searchText);
                    ConsoleUI.WriteInfo("No tasks found by this search.");
                }
                else
                {
                    ConsoleUI.DrawResultSummary(totalMyTasksCount, myTasks.Count, searchText);

                    foreach (var projectTask in myTasks)
                    {
                        string status = GetStatusText(projectTask.ProjectTaskStatus);
                        string priority = GetPriorityText(projectTask.ProjectTaskPriority);
                        string deadline = "-";

                        if (projectTask.ProjectTaskDeadline.HasValue)
                        {
                            deadline = projectTask.ProjectTaskDeadline.Value.ToString("yyyy-MM-dd");
                        }

                        ConsoleUI.Yellow($"  [{projectTask.ProjectTaskId}]  {projectTask.ProjectTaskTitle}");
                        ConsoleUI.Yellow($"        Status: {status}  Priority: {priority}  Project: {projectTask.Project?.ProjectName ?? "-"}  Deadline: {deadline}");
                        Console.WriteLine();
                    }
                }

                ConsoleUI.DrawListActionMenu(searchText, sortName);

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            searchText = ConsoleUI.Prompt("Search by task title or project");
                            break;
                        }
                    case "2":
                        {
                            ConsoleUI.DrawHeader("Sort Tasks");
                            ConsoleUI.DrawMenuItem("1", "Deadline nearest");
                            ConsoleUI.DrawMenuItem("2", "Priority high first");
                            ConsoleUI.DrawMenuItem("3", "Status");
                            ConsoleUI.DrawMenuItem("4", "Project A-Z");
                            ConsoleUI.DrawMenuItem("5", "Title A-Z");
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




        public async Task CreateTaskAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowOwnedProjectsAsync();

                string projectIdInput = ConsoleUI.Prompt("Project ID");

                int projectId = ConsoleUI.ReadInt(projectIdInput);

                if (!ConsoleUI.IsInt(projectIdInput))
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string title = ConsoleUI.Prompt("Task Title");
                    string description = ConsoleUI.Prompt("Description");
                    string priorityInput = ConsoleUI.Prompt("Priority (1=Low, 2=Medium, 3=High)");
                    int priority = ConsoleUI.ReadInt(priorityInput, 2);
                    string deadlineInput = ConsoleUI.Prompt("Deadline (yyyy-MM-dd, or leave blank)");
                    DateTime? deadline = null;

                    if (ConsoleUI.IsDateTime(deadlineInput))
                    {
                        deadline = ConsoleUI.ReadDateTime(deadlineInput, DateTime.Now);
                    }

                    var projectMembers = await _projectService.GetProjectMembersAsync(projectId);
                    int? assignedUserId = null;

                    if (projectMembers.Count > 0)
                    {
                        Console.WriteLine();
                        ConsoleUI.Yellow("  Project Members:");
                        Console.WriteLine();
                        foreach (var m in projectMembers)
                        {
                            ConsoleUI.Yellow($"  {m.User?.UserUsername}  —  {m.User?.UserProfile?.UserProfileRole ?? "-"}");
                        }

                        string assignInput = ConsoleUI.Prompt("Assign to (username, or leave blank)");

                        if (!string.IsNullOrWhiteSpace(assignInput))
                        {
                            var assignedMember = projectMembers.FirstOrDefault(m => m.User?.UserUsername == assignInput);
                            if (assignedMember != null)
                            {
                                assignedUserId = assignedMember.UserId;
                            }
                            else
                            {
                                ConsoleUI.WriteWarning("User not found — task will be unassigned.");
                            }
                        }
                    }

                    var result = await _taskService.CreateTaskAsync(
                        projectId, assignedUserId, title, description, priority, deadline,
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

        public async Task EditTaskAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowOwnedProjectsAsync();

                string projectIdInput = ConsoleUI.Prompt("Project ID");

                int projectId = ConsoleUI.ReadInt(projectIdInput);

                if (!ConsoleUI.IsInt(projectIdInput))
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    await ShowAllProjectTasksAsync(projectId);

                    string taskIdInput = ConsoleUI.Prompt("Task ID to edit");

                    int taskId = ConsoleUI.ReadInt(taskIdInput);

                    if (!ConsoleUI.IsInt(taskIdInput))
                    {
                        ConsoleUI.WriteError("Invalid task ID.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        string title = ConsoleUI.Prompt("New Title");
                        string description = ConsoleUI.Prompt("New Description");
                        string priorityInput = ConsoleUI.Prompt("Priority (1=Low, 2=Medium, 3=High)");
                        int priority = ConsoleUI.ReadInt(priorityInput, 2);
                        string deadlineInput = ConsoleUI.Prompt("Deadline (yyyy-MM-dd, or leave blank)");
                        DateTime? deadline = null;

                        if (ConsoleUI.IsDateTime(deadlineInput))
                        {
                            deadline = ConsoleUI.ReadDateTime(deadlineInput, DateTime.Now);
                        }

                        var result = await _taskService.EditTaskAsync(taskId, title, description, priority, deadline,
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

        public async Task DeleteTaskAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowOwnedProjectsAsync();

                string projectIdInput = ConsoleUI.Prompt("Project ID");

                int projectId = ConsoleUI.ReadInt(projectIdInput);

                if (!ConsoleUI.IsInt(projectIdInput))
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    await ShowAllProjectTasksAsync(projectId);

                    string taskIdInput = ConsoleUI.Prompt("Task ID to delete");

                    int taskId = ConsoleUI.ReadInt(taskIdInput);

                    if (!ConsoleUI.IsInt(taskIdInput))
                    {
                        ConsoleUI.WriteError("Invalid task ID.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var result = await _taskService.DeleteTaskAsync(taskId, CurrentSession.LoggedInUser.UserId);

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

        public async Task UpdateTaskStatusAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks Status");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyAssignedTasksAsync();

                string taskIdInput = ConsoleUI.Prompt("Task ID");

                int taskId = ConsoleUI.ReadInt(taskIdInput);

                if (!ConsoleUI.IsInt(taskIdInput))
                {
                    ConsoleUI.WriteError("Invalid task ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string statusInput = ConsoleUI.Prompt("New Status (1=To Do, 2=In Progress, 3=Done)");
                    int newStatus = ConsoleUI.ReadInt(statusInput, 1);

                    var result = await _taskService.UpdateTaskStatusAsync(taskId, newStatus, CurrentSession.LoggedInUser.UserId);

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

        public async Task ViewCommentsAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Comments");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyAssignedTasksAsync();

                string taskIdInput = ConsoleUI.Prompt("Task ID to view comments");

                int taskId = ConsoleUI.ReadInt(taskIdInput);

                if (!ConsoleUI.IsInt(taskIdInput))
                {
                    ConsoleUI.WriteError("Invalid task ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var comments = await _taskService.GetTaskCommentsAsync(taskId);

                    ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser.UserUsername}'s Comments");

                    if (comments.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No comments found.");
                    }
                    else
                    {
                        ConsoleUI.Yellow("  Comments:");
                        Console.WriteLine();

                        foreach (var comment in comments)
                        {
                            string username = comment.User?.UserUsername ?? "-";
                            ConsoleUI.Yellow($"  [{comment.TaskCommentId}]  {username}");
                            ConsoleUI.Yellow($"       {comment.TaskCommentText}");
                            ConsoleUI.Yellow($"       Created: {comment.TaskCommentCreatedAt:yyyy-MM-dd HH:mm}");
                            Console.WriteLine();
                        }
                    }

                    ConsoleUI.PressEnterToGoBack();
                }
            }
        }

        public async Task AddCommentAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Comments");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyAssignedTasksAsync();

                string taskIdInput = ConsoleUI.Prompt("Task ID");

                int taskId = ConsoleUI.ReadInt(taskIdInput);

                if (!ConsoleUI.IsInt(taskIdInput))
                {
                    ConsoleUI.WriteError("Invalid task ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string text = ConsoleUI.Prompt("Comment");
                    var result = await _taskService.AddTaskCommentAsync(taskId, CurrentSession.LoggedInUser.UserId, text);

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

        public async Task EditCommentAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Comments");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyAssignedTasksAsync();

                string taskIdInput = ConsoleUI.Prompt("Task ID to view comments");

                int taskId = ConsoleUI.ReadInt(taskIdInput);

                if (!ConsoleUI.IsInt(taskIdInput))
                {
                    ConsoleUI.WriteError("Invalid task ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var comments = await _taskService.GetTaskCommentsAsync(taskId);

                    if (comments.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No comments found.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        Console.WriteLine();
                        ConsoleUI.Yellow("  Comments:");
                        Console.WriteLine();
                        foreach (var c in comments)
                        {
                            ConsoleUI.Yellow($"  [{c.TaskCommentId}]  {c.User?.UserUsername}: {c.TaskCommentText}");
                        }

                        string commentIdInput = ConsoleUI.Prompt("Comment ID to edit");

                        int commentId = ConsoleUI.ReadInt(commentIdInput);

                        if (!ConsoleUI.IsInt(commentIdInput))
                        {
                            ConsoleUI.WriteError("Invalid comment ID.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            string newText = ConsoleUI.Prompt("New text");
                            var result = await _taskService.EditTaskCommentAsync(commentId, CurrentSession.LoggedInUser.UserId, newText);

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

        public async Task DeleteCommentAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Comments");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyAssignedTasksAsync();

                string taskIdInput = ConsoleUI.Prompt("Task ID to view comments");

                int taskId = ConsoleUI.ReadInt(taskIdInput);

                if (!ConsoleUI.IsInt(taskIdInput))
                {
                    ConsoleUI.WriteError("Invalid task ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var comments = await _taskService.GetTaskCommentsAsync(taskId);

                    if (comments.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No comments found.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        Console.WriteLine();
                        ConsoleUI.Yellow("  Comments:");
                        Console.WriteLine();
                        foreach (var c in comments)
                        {
                            ConsoleUI.Yellow($"  [{c.TaskCommentId}]  {c.User?.UserUsername}: {c.TaskCommentText}");
                        }

                        string commentIdInput = ConsoleUI.Prompt("Comment ID to delete");

                        int commentId = ConsoleUI.ReadInt(commentIdInput);

                        if (!ConsoleUI.IsInt(commentIdInput))
                        {
                            ConsoleUI.WriteError("Invalid comment ID.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            var result = await _taskService.DeleteTaskCommentAsync(commentId, CurrentSession.LoggedInUser.UserId);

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

        public async Task MarkAllTasksDoneAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks Status");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowOwnedProjectsAsync();

                string input = ConsoleUI.Prompt("Project ID");

                int projectId = ConsoleUI.ReadInt(input);

                if (!ConsoleUI.IsInt(input))
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _taskService.MarkAllProjectTasksDoneAsync(projectId, CurrentSession.LoggedInUser.UserId);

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
        private string GetStatusText(ProjectTaskStatus statusId)
        {
            string status = "?";

            switch (statusId)
            {
                case ProjectTaskStatus.Todo:
                    {
                        status = "To Do";
                        break;
                    }
                case ProjectTaskStatus.InProgress:
                    {
                        status = "In Progress";
                        break;
                    }
                case ProjectTaskStatus.Done:
                    {
                        status = "Done";
                        break;
                    }
                default:
                    {
                        status = "?";
                        break;
                    }
            }

            return status;
        }

        private string GetPriorityText(ProjectTaskPriority priorityId)
        {
            string priority = "?";

            switch (priorityId)
            {
                case ProjectTaskPriority.Low:
                    {
                        priority = "Low";
                        break;
                    }
                case ProjectTaskPriority.Medium:
                    {
                        priority = "Medium";
                        break;
                    }
                case ProjectTaskPriority.High:
                    {
                        priority = "High";
                        break;
                    }
                default:
                    {
                        priority = "?";
                        break;
                    }
            }

            return priority;
        }

    }
}
