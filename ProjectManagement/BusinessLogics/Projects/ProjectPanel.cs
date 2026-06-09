using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.BusinessLogics.Projects
{
    public class ProjectPanel
    {
        private readonly ProjectService _projectService;
        private readonly UserService _userService;

        private const int PageSize = 5;

        public ProjectPanel(ProjectService projectService, UserService userService)
        {
            _projectService = projectService;
            _userService = userService;
        }

        public async Task CreateProjectAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string name = ConsoleUI.Prompt("Project Name");
                string description = ConsoleUI.Prompt("Description");

                if (string.IsNullOrWhiteSpace(name))
                {
                    ConsoleUI.WriteError("Project name is required.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _projectService.CreateProjectAsync(
                        name, description, CurrentSession.LoggedInUser.UserId);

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

        public async Task ViewMyProjectsAsync()
        {
            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.DrawHeader("Projects");
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string searchText = string.Empty;
                string sortInput = "1";
                bool isRunning = true;

                while (isRunning)
                {
                    ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser.UserUsername}'s Projects");

                    var allProjects = await _projectService.GetMyProjectsPagedAsync(
                        CurrentSession.LoggedInUser.UserId, 1, 1000);

                    var projects = allProjects.ToList();
                    int totalProjectsCount = projects.Count;

                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        projects = projects.Where(project =>
                            project.ProjectName.ToLower().Contains(searchText.ToLower()) ||
                            (project.Owner != null && project.Owner.UserUsername.ToLower().Contains(searchText.ToLower()))).ToList();
                    }

                    string sortName = "Project name A-Z";

                    switch (sortInput)
                    {
                        case "2":
                            {
                                projects = projects.OrderByDescending(project => project.ProjectCreatedAt).ToList();
                                sortName = "Newest first";
                                break;
                            }
                        case "3":
                            {
                                projects = projects.OrderBy(project => project.ProjectStatus).ThenBy(project => project.ProjectName).ToList();
                                sortName = "Status";
                                break;
                            }
                        case "4":
                            {
                                projects = projects.OrderBy(project => project.Owner?.UserUsername).ThenBy(project => project.ProjectName).ToList();
                                sortName = "Owner A-Z";
                                break;
                            }
                        default:
                            {
                                projects = projects.OrderBy(project => project.ProjectName).ToList();
                                sortName = "Project name A-Z";
                                break;
                            }
                    }

                    if (allProjects.Count == 0)
                    {
                        ConsoleUI.WriteInfo("No projects found.");
                    }
                    else if (projects.Count == 0)
                    {
                        ConsoleUI.DrawResultSummary(totalProjectsCount, projects.Count, searchText);
                        ConsoleUI.WriteInfo("No projects found by this search.");
                    }
                    else
                    {
                        ConsoleUI.DrawResultSummary(totalProjectsCount, projects.Count, searchText);

                        foreach (var project in projects)
                        {
                            ConsoleUI.Yellow($"  [{project.ProjectId}]  {project.ProjectName}  [{project.ProjectStatus}]  Owner: {project.Owner?.UserUsername ?? "-"}");
                        }
                    }

                    ConsoleUI.DrawListActionMenu(searchText, sortName);
                    string choice = ConsoleUI.Choice();

                    switch (choice)
                    {
                        case "1":
                            {
                                searchText = ConsoleUI.Prompt("Search by project name or owner");
                                break;
                            }
                        case "2":
                            {
                                ConsoleUI.DrawHeader("Sort Projects");
                                ConsoleUI.DrawMenuItem("1", "Project name A-Z");
                                ConsoleUI.DrawMenuItem("2", "Newest first");
                                ConsoleUI.DrawMenuItem("3", "Status");
                                ConsoleUI.DrawMenuItem("4", "Owner A-Z");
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

        public async Task ViewProjectMembersAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                if (projects.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();

                    foreach (var project in projects)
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
                        ConsoleUI.DrawHeader("Project Members");

                        var projectMembers = await _projectService.GetProjectMembersAsync(projectId);

                        if (projectMembers.Count == 0)
                        {
                            ConsoleUI.WriteInfo("No members found for this project.");
                        }
                        else
                        {
                            ConsoleUI.Yellow("  Project Members:");
                            Console.WriteLine();

                            foreach (var member in projectMembers)
                            {
                                string username = member.User?.UserUsername ?? "-";
                                string profileRole = member.User?.UserProfile?.UserProfileRole ?? "-";

                                ConsoleUI.Yellow($"  {username,-20}  Position: {profileRole,-25}  Project Role: {member.ProjectMemberRole}");
                            }
                        }

                        ConsoleUI.PressEnterToGoBack();
                    }
                }
            }
        }

        public async Task AddMemberAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                if (projects.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();

                    foreach (var project in projects)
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
                        string searchText = string.Empty;
                        string sortInput = "1";
                        bool isRunning = true;

                        while (isRunning)
                        {
                            ConsoleUI.DrawHeader("Add Member To Project");

                            var allAvailableUsers = await _projectService.GetNonMembersAsync(projectId);
                            var availableUsers = allAvailableUsers.ToList();
                            int totalAvailableUsersCount = availableUsers.Count;

                            if (!string.IsNullOrWhiteSpace(searchText))
                            {
                                availableUsers = availableUsers.Where(user =>
                                    user.UserUsername.ToLower().Contains(searchText.ToLower()) ||
                                    (user.UserProfile != null && user.UserProfile.UserProfileRole.ToLower().Contains(searchText.ToLower()))).ToList();
                            }

                            string sortName = "Username A-Z";

                            switch (sortInput)
                            {
                                case "2":
                                    {
                                        availableUsers = availableUsers.OrderBy(user => user.UserProfile?.UserProfileRole).ThenBy(user => user.UserUsername).ToList();
                                        sortName = "Role A-Z";
                                        break;
                                    }
                                default:
                                    {
                                        availableUsers = availableUsers.OrderBy(user => user.UserUsername).ToList();
                                        sortName = "Username A-Z";
                                        break;
                                    }
                            }

                            if (allAvailableUsers.Count == 0)
                            {
                                ConsoleUI.WriteInfo("No available users to add.");
                            }
                            else if (availableUsers.Count == 0)
                            {
                                ConsoleUI.DrawResultSummary(totalAvailableUsersCount, availableUsers.Count, searchText);
                                ConsoleUI.WriteInfo("No available users found by this search.");
                            }
                            else
                            {
                                ConsoleUI.DrawResultSummary(totalAvailableUsersCount, availableUsers.Count, searchText);
                                ConsoleUI.Yellow("  Available Users:");
                                Console.WriteLine();

                                foreach (var user in availableUsers)
                                {
                                    ConsoleUI.Yellow($"  {user.UserUsername,-20}  {user.UserProfile?.UserProfileRole ?? "-"}");
                                }
                            }

                            Console.WriteLine();
                            ConsoleUI.DrawLine('─');
                            ConsoleUI.Yellow($"  Search: {(string.IsNullOrWhiteSpace(searchText) ? "all records" : searchText)}");
                            ConsoleUI.Yellow($"  Sort: {sortName}");
                            ConsoleUI.DrawLine('─');
                            ConsoleUI.DrawMenuItem("1", "Search");
                            ConsoleUI.DrawMenuItem("2", "Sort");
                            ConsoleUI.DrawMenuItem("3", "Clear Search");
                            ConsoleUI.DrawMenuItem("4", "Default Sort");
                            ConsoleUI.DrawMenuItem("5", "Select User To Add");
                            ConsoleUI.DrawMenuItemExit();

                            string choice = ConsoleUI.Choice();

                            switch (choice)
                            {
                                case "1":
                                    {
                                        searchText = ConsoleUI.Prompt("Search by username or role");
                                        break;
                                    }
                                case "2":
                                    {
                                        ConsoleUI.DrawHeader("Sort Available Users");
                                        ConsoleUI.DrawMenuItem("1", "Username A-Z");
                                        ConsoleUI.DrawMenuItem("2", "Role A-Z");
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
                                case "5":
                                    {
                                        string username = ConsoleUI.Prompt("Username to add");
                                        var targetUser = availableUsers.FirstOrDefault(user =>
                                            user.UserUsername.ToLower() == username.ToLower());

                                        if (targetUser == null)
                                        {
                                            ConsoleUI.WriteError("User not found or not available.");
                                            ConsoleUI.PressEnterToContinue();
                                        }
                                        else
                                        {
                                            ConsoleUI.DrawHeader("Choose Project Role");

                                            ConsoleUI.Yellow($"  Selected user: {targetUser.UserUsername}");
                                            ConsoleUI.Yellow($"  User profile position: {targetUser.UserProfile?.UserProfileRole ?? "-"}");

                                            Console.WriteLine();
                                            ConsoleUI.Yellow("  Project Roles:");
                                            Console.WriteLine();

                                            ConsoleUI.DrawMenuItem("1", "Team Lead");
                                            ConsoleUI.DrawMenuItem("2", "Product Manager");
                                            ConsoleUI.DrawMenuItem("3", "Developer");
                                            ConsoleUI.DrawMenuItem("4", "Designer");
                                            ConsoleUI.DrawMenuItem("5", "Tester");

                                            string roleInput = ConsoleUI.Choice();

                                            ProjectMemberRole projectMemberRole = ProjectMemberRole.Developer;

                                            switch (roleInput)
                                            {
                                                case "1":
                                                    {
                                                        projectMemberRole = ProjectMemberRole.TeamLead;
                                                        break;
                                                    }
                                                case "2":
                                                    {
                                                        projectMemberRole = ProjectMemberRole.ProductManager;
                                                        break;
                                                    }
                                                case "3":
                                                    {
                                                        projectMemberRole = ProjectMemberRole.Developer;
                                                        break;
                                                    }
                                                case "4":
                                                    {
                                                        projectMemberRole = ProjectMemberRole.Designer;
                                                        break;
                                                    }
                                                case "5":
                                                    {
                                                        projectMemberRole = ProjectMemberRole.Tester;
                                                        break;
                                                    }
                                                default:
                                                    {
                                                        projectMemberRole = ProjectMemberRole.Developer;
                                                        break;
                                                    }
                                            }

                                            var result = await _projectService.AddMemberToProjectAsync(
                                                projectId,
                                                targetUser.UserId,
                                                CurrentSession.LoggedInUser.UserId,
                                                projectMemberRole);

                                            if (result.IsError)
                                            {
                                                ConsoleUI.WriteError(result.ErrorMessage);
                                                ConsoleUI.PressEnterToContinue();
                                            }
                                            else
                                            {
                                                ConsoleUI.WriteSuccess(result.SuccessMessage);
                                                ConsoleUI.PressEnterToContinue();
                                                isRunning = false;
                                            }
                                        }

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
            }
        }

        public async Task RemoveMemberAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                if (projects.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();
                    foreach (var p in projects)
                    {
                        ConsoleUI.Yellow($"  [{p.ProjectId}]  {p.ProjectName}");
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
                        var projectMembers = await _projectService.GetProjectMembersAsync(projectId);
                        projectMembers = projectMembers
                            .Where(m => m.UserId != CurrentSession.LoggedInUser.UserId)
                            .ToList();

                        if (projectMembers.Count == 0)
                        {
                            ConsoleUI.WriteInfo("No project members to remove.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            Console.WriteLine();
                            ConsoleUI.Yellow("  Project Members:");
                            Console.WriteLine();
                            foreach (var m in projectMembers)
                            {
                                ConsoleUI.Yellow($"  {m.User?.UserUsername,-20}  {m.ProjectMemberRole}");
                            }

                            string username = ConsoleUI.Prompt("Username to remove");
                            var targetMember = projectMembers.FirstOrDefault(m => m.User?.UserUsername == username);

                            if (targetMember == null)
                            {
                                ConsoleUI.WriteError("User not found in project members.");
                                ConsoleUI.PressEnterToGoBack();
                            }
                            else
                            {
                                var result = await _projectService.RemoveMemberFromProjectAsync(
                                    projectId, targetMember.UserId, CurrentSession.LoggedInUser.UserId);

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

        public async Task AddMemberToGroupAsync(ChatService chatService)
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                if (projects.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();
                    foreach (var p in projects)
                    {
                        ConsoleUI.Yellow($"  [{p.ProjectId}]  {p.ProjectName}");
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
                        var groups = await chatService.GetMyGroupsAsync(CurrentSession.LoggedInUser.UserId);
                        var projectGroups = groups.Where(g => g.ProjectId == projectId).ToList();

                        if (projectGroups.Count == 0)
                        {
                            ConsoleUI.WriteInfo("No group chats found for this project.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            Console.WriteLine();
                            ConsoleUI.Yellow("  Project Group Chats:");
                            Console.WriteLine();
                            foreach (var g in projectGroups)
                            {

                                ConsoleUI.Yellow($"  [{g.ChatGroupId}]  {g.ChatGroupName}");
                            }

                            string groupIdInput = ConsoleUI.Prompt("Group ID");

                            int groupId = ConsoleUI.ReadInt(groupIdInput);

                            if (!ConsoleUI.IsInt(groupIdInput))
                            {
                                ConsoleUI.WriteError("Invalid group ID.");
                                ConsoleUI.PressEnterToGoBack();
                            }
                            else
                            {
                                var projectMembers = await _projectService.GetProjectMembersAsync(projectId);

                                if (projectMembers.Count == 0)
                                {
                                    ConsoleUI.WriteInfo("No project members available.");
                                    ConsoleUI.PressEnterToGoBack();
                                }
                                else
                                {
                                    Console.WriteLine();
                                    ConsoleUI.Yellow("  Project Members:");
                                    Console.WriteLine();
                                    foreach (var m in projectMembers)
                                    {
                                        ConsoleUI.Yellow($"  {m.User?.UserUsername}");
                                    }

                                    string username = ConsoleUI.Prompt("Username to add to group");
                                    var targetMember = projectMembers.FirstOrDefault(m => m.User?.UserUsername == username);

                                    if (targetMember == null)
                                    {
                                        ConsoleUI.WriteError("User not found in project members.");
                                        ConsoleUI.PressEnterToGoBack();
                                    }
                                    else
                                    {
                                        var result = await chatService.AddMemberToGroupAsync(
                                            groupId, targetMember.UserId, CurrentSession.LoggedInUser.UserId);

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
            }
        }

        public async Task ChangeProjectStatusAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(
                    CurrentSession.LoggedInUser.UserId, 1, 100);

                var owned = projects.Where(p => p.OwnerId == CurrentSession.LoggedInUser.UserId).ToList();

                if (owned.Count == 0)
                {
                    ConsoleUI.WriteInfo("You have no projects as Team Lead.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.Yellow("  Your Projects:");
                    Console.WriteLine();
                    foreach (var p in owned)
                    {
                        ConsoleUI.Yellow($"  [{p.ProjectId}]  [{p.ProjectStatus}]  {p.ProjectName}");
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
                        Console.WriteLine();
                        ConsoleUI.Yellow("  Statuses:");
                        ConsoleUI.Yellow("  [1] Active");
                        ConsoleUI.Yellow("  [2] Completed");
                        ConsoleUI.Yellow("  [3] Archived");

                        string statusInput = ConsoleUI.Prompt("New Status");
                        int status = ConsoleUI.ReadInt(statusInput);

                        if (!ConsoleUI.IsInt(statusInput) || status < 1 || status > 3)
                        {
                            ConsoleUI.WriteError("Invalid status.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            var result = await _projectService.UpdateProjectStatusAsync(
                                projectId, (ProjectStatus)status, CurrentSession.LoggedInUser.UserId);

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
}
