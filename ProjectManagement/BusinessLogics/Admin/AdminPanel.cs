using ProjectManagement.UI;
using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.Dictionaries;
using ProjectManagement.Models;

namespace ProjectManagement.BusinessLogics.Admin
{
    public class AdminPanel
    {
        private readonly AdminService _adminService;
        private readonly ReportService _reportService;
        private readonly UserService _userService;

        private const int PageSize = 10;

        public AdminPanel(AdminService adminService, ReportService reportService, UserService userService)
        {
            _adminService = adminService;
            _reportService = reportService;
            _userService = userService;
        }

        private async Task ShowAllUsersAsync()
        {
            string searchText = string.Empty;
            string sortInput = "1";
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader("Users");

                var allUsers = await _adminService.GetAllUsersAsync();
                var users = allUsers.ToList();
                int totalUsersCount = users.Count;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    users = users.Where(user =>
                        user.UserUsername.ToLower().Contains(searchText.ToLower()) ||
                        user.UserEmail.ToLower().Contains(searchText.ToLower())).ToList();
                }

                string sortName = "Username A-Z";

                switch (sortInput)
                {
                    case "2":
                        {
                            users = users.OrderBy(user => user.UserEmail).ToList();
                            sortName = "Email A-Z";
                            break;
                        }
                    case "3":
                        {
                            users = users.OrderBy(user => user.UserRole).ThenBy(user => user.UserUsername).ToList();
                            sortName = "Role";
                            break;
                        }
                    case "4":
                        {
                            users = users.OrderByDescending(user => user.UserIsBlocked).ThenBy(user => user.UserUsername).ToList();
                            sortName = "Blocked first";
                            break;
                        }
                    default:
                        {
                            users = users.OrderBy(user => user.UserUsername).ToList();
                            sortName = "Username A-Z";
                            break;
                        }
                }

                if (users.Count == 0)
                {
                    ConsoleUI.DrawResultSummary(totalUsersCount, users.Count, searchText);
                    ConsoleUI.WriteInfo("No users found.");
                }
                else
                {
                    ConsoleUI.DrawResultSummary(totalUsersCount, users.Count, searchText);
                    ConsoleUI.Yellow($"{"ID",-5} {"Username",-15} {"Email",-25} {"Role",-8} {"Blocked",-8}");
                    ConsoleUI.Yellow(new string('-', 65));

                    foreach (var user in users)
                    {
                        string role = user.UserRole == UserRole.Admin ? "Admin" : "User";
                        string blocked = user.UserIsBlocked ? "Yes" : "No";
                        ConsoleUI.Yellow($"{user.UserId,-5} {user.UserUsername,-15} {user.UserEmail,-25} {role,-8} {blocked,-8}");
                    }
                }

                ConsoleUI.DrawListActionMenu(searchText, sortName);
                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            searchText = ConsoleUI.Prompt("Search by username or email");
                            break;
                        }
                    case "2":
                        {
                            ConsoleUI.DrawHeader("Sort Users");
                            ConsoleUI.DrawMenuItem("1", "Username A-Z");
                            ConsoleUI.DrawMenuItem("2", "Email A-Z");
                            ConsoleUI.DrawMenuItem("3", "Role");
                            ConsoleUI.DrawMenuItem("4", "Blocked first");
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

        public async Task ViewAllUsersAsync()
        {
            await ShowAllUsersAsync();
        }

        public async Task ViewMyProfileAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Profile");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
            }
            else
            {
                var result = await _userService.GetUserByIdAsync(CurrentSession.LoggedInUser.UserId);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                }
                else
                {
                    ConsoleUI.Yellow($"  Username:     {result.User!.UserUsername}");
                    ConsoleUI.Yellow($"  Email:        {result.User.UserEmail}");
                    ConsoleUI.Yellow($"  Role:         {(result.User.UserRole == UserRole.Admin ? "Admin" : "User")}");
                    ConsoleUI.Yellow($"  First Name:   {result.User.UserProfile?.UserProfileFirstName ?? "-"}");
                    ConsoleUI.Yellow($"  Last Name:    {result.User.UserProfile?.UserProfileLastName ?? "-"}");
                    ConsoleUI.Yellow($"  Job Role:     {result.User.UserProfile?.UserProfileRole ?? "-"}");
                    ConsoleUI.Yellow($"  Member Since: {result.User.UserCreatedAt:yyyy-MM-dd}");
                }
            }

            ConsoleUI.PressEnterToGoBack();
        }

        public async Task EditProfileAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Profile");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string newUsername = ConsoleUI.Prompt("New Username (leave blank to keep current)");
                bool usernameOk = true;

                if (!string.IsNullOrWhiteSpace(newUsername))
                {
                    var usernameResult = await _userService.UpdateUsernameAsync(
                        CurrentSession.LoggedInUser.UserId, newUsername);

                    if (usernameResult.IsError)
                    {
                        ConsoleUI.WriteError(usernameResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                        usernameOk = false;
                    }
                    else
                    {
                        CurrentSession.LoggedInUser.UserUsername = newUsername;
                        ConsoleUI.WriteSuccess(usernameResult.SuccessMessage);
                    }
                }

                if (usernameOk)
                {
                    string firstName = ConsoleUI.Prompt("First Name");
                    string lastName = ConsoleUI.Prompt("Last Name");
                    string bio = ConsoleUI.Prompt("Role (required)");
                    string newEmail = ConsoleUI.Prompt("New Email (leave blank to keep current)");

                    if (string.IsNullOrWhiteSpace(bio))
                    {
                        ConsoleUI.WriteError("Role is required.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var profileResult = await _userService.UpdateProfileAsync(
                        CurrentSession.LoggedInUser.UserId, firstName, lastName, bio);

                        if (profileResult.IsError)
                        {
                            ConsoleUI.WriteError(profileResult.ErrorMessage);
                        }
                        else
                        {
                            ConsoleUI.WriteSuccess(profileResult.SuccessMessage);
                        }

                        if (!string.IsNullOrWhiteSpace(newEmail))
                        {
                            var emailResult = await _userService.ChangeEmailAsync(
                                CurrentSession.LoggedInUser.UserId, newEmail);

                            if (emailResult.IsError)
                            {
                                ConsoleUI.WriteError(emailResult.ErrorMessage);
                            }
                            else
                            {
                                ConsoleUI.WriteSuccess(emailResult.SuccessMessage);
                            }
                        }

                        ConsoleUI.PressEnterToContinue();
                    }
                }
            }
        }

        public async Task ChangePasswordAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Settings");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string currentPassword = ConsoleUI.Prompt("Current Password");
                string newPassword = ConsoleUI.Prompt("New Password");

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ConsoleUI.WriteError("New password cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _userService.ChangePasswordAsync(
                        CurrentSession.LoggedInUser.UserId, currentPassword, newPassword);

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

        public async Task ViewSettingsAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Settings");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var user = await _userService.GetUserByIdAsync(CurrentSession.LoggedInUser.UserId);
                ConsoleUI.Yellow($"  Password:  {user.User?.UserPassword ?? "-"}");
                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task BlockUserAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Actions");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowAllUsersAsync();

                string input = ConsoleUI.Prompt("User ID to block");

                int userId = ConsoleUI.ReadInt(input);

                if (!ConsoleUI.IsInt(input))
                {
                    ConsoleUI.WriteError("Invalid user ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _adminService.BlockUserAsync(userId, CurrentSession.LoggedInUser.UserId);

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

        public async Task UnblockUserAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Actions");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowAllUsersAsync();

                string input = ConsoleUI.Prompt("User ID to unblock");

                int userId = ConsoleUI.ReadInt(input);

                if (!ConsoleUI.IsInt(input))
                {
                    ConsoleUI.WriteError("Invalid user ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _adminService.UnblockUserAsync(userId, CurrentSession.LoggedInUser.UserId);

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

        public async Task DeleteUserAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Actions");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowAllUsersAsync();

                string input = ConsoleUI.Prompt("User ID to delete");

                int userId = ConsoleUI.ReadInt(input);

                if (!ConsoleUI.IsInt(input))
                {
                    ConsoleUI.WriteError("Invalid user ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _adminService.DeleteUserAsync(userId, CurrentSession.LoggedInUser.UserId);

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

        public async Task DeleteAllUsersAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Actions");
            ConsoleUI.WriteWarning("This will permanently delete ALL non-admin users and their data.");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string confirm = ConsoleUI.Prompt("Type YES to confirm");

                if (confirm != "YES")
                {
                    ConsoleUI.WriteWarning("Cancelled.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _adminService.DeleteAllUsersAsync(CurrentSession.LoggedInUser.UserId);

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

        public async Task ViewActivityLogsAsync()
        {
            int pageNumber = 1;
            string searchText = string.Empty;
            string sortInput = "1";
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"Activity Logs - Page {pageNumber}");

                var pageLogs = await _adminService.GetActivityLogsPagedAsync(pageNumber, PageSize);
                var logs = pageLogs.ToList();
                int totalLogsCount = logs.Count;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    logs = logs.Where(log =>
                        (log.User != null && log.User.UserUsername.ToLower().Contains(searchText.ToLower())) ||
                        (log.ActivityLogDescription != null && log.ActivityLogDescription.ToLower().Contains(searchText.ToLower()))).ToList();
                }

                string sortName = "Newest first";

                switch (sortInput)
                {
                    case "2":
                        {
                            logs = logs.OrderBy(log => log.ActivityLogCreatedAt).ToList();
                            sortName = "Oldest first";
                            break;
                        }
                    case "3":
                        {
                            logs = logs.OrderBy(log => log.User?.UserUsername).ToList();
                            sortName = "Username A-Z";
                            break;
                        }
                    case "4":
                        {
                            logs = logs.OrderBy(log => log.ActivityLogType).ToList();
                            sortName = "Activity type";
                            break;
                        }
                    default:
                        {
                            logs = logs.OrderByDescending(log => log.ActivityLogCreatedAt).ToList();
                            sortName = "Newest first";
                            break;
                        }
                }

                if (pageLogs.Count == 0)
                {
                    ConsoleUI.WriteInfo("No logs found on this page.");
                }
                else if (logs.Count == 0)
                {
                    ConsoleUI.DrawResultSummary(totalLogsCount, logs.Count, searchText);
                    ConsoleUI.WriteInfo("No logs found by this search on this page.");
                }
                else
                {
                    ConsoleUI.DrawResultSummary(totalLogsCount, logs.Count, searchText);

                    foreach (var log in logs)
                    {
                        ConsoleUI.Yellow($"  [{log.ActivityLogCreatedAt:yyyy-MM-dd HH:mm}]  {log.User?.UserUsername ?? "?",-15}  {log.ActivityLogType}  {log.ActivityLogDescription}");
                    }
                }

                ConsoleUI.DrawPagedListActionMenu(searchText, sortName);
                string choice = ConsoleUI.Choice();

                switch (choice.ToUpper())
                {
                    case "1":
                        {
                            searchText = ConsoleUI.Prompt("Search by username or log text");
                            break;
                        }
                    case "2":
                        {
                            ConsoleUI.DrawHeader("Sort Logs");
                            ConsoleUI.DrawMenuItem("1", "Newest first");
                            ConsoleUI.DrawMenuItem("2", "Oldest first");
                            ConsoleUI.DrawMenuItem("3", "Username A-Z");
                            ConsoleUI.DrawMenuItem("4", "Activity type");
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
                    case "N":
                        {
                            if (pageLogs.Count > 0)
                            {
                                pageNumber++;
                            }
                            break;
                        }
                    case "P":
                        {
                            if (pageNumber > 1)
                            {
                                pageNumber--;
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

        public async Task ViewReportsAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Panel — Reports");

                ConsoleUI.DrawMenuItem("1", "Users with Messages");
                ConsoleUI.DrawMenuItem("2", "Projects with Tasks");
                ConsoleUI.DrawMenuItem("3", "Completed Task Percentage");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            ConsoleUI.DrawHeader("Users with Messages");
                            var r1 = await _reportService.GetUsersWithMessagesAsync();

                            foreach (var r in r1)
                            {
                                ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                            }
                            ConsoleUI.PressEnterToGoBack();
                            break;
                        }

                    case "2":
                        {
                            ConsoleUI.DrawHeader("Projects with Tasks");
                            var r2 = await _reportService.GetProjectsWithTasksAsync();

                            foreach (var r in r2)
                            {
                                ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                            }

                            ConsoleUI.PressEnterToGoBack();
                            break;
                        }

                    case "3":
                        {
                            ConsoleUI.DrawHeader("Completed Task Percentage");
                            var r3 = await _reportService.GetCompletedTaskPercentageAsync();

                            foreach (var r in r3)
                            {
                                ConsoleUI.Yellow($"  {r.ReportLabel}: {r.ReportValue}");
                            }
                            ConsoleUI.PressEnterToGoBack();
                            break;
                        }

                    case "0":
                        {
                            isRunning = false;
                            break;

                        }
                    default:
                        ConsoleUI.WriteWarning("Invalid option.");
                        ConsoleUI.PressEnterToContinue();
                        break;
                }
            }
        }

        public async Task DeleteAccountAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Settings");
            ConsoleUI.WriteWarning("This will permanently delete your account and all your data.");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string password = ConsoleUI.Prompt("Enter your password to confirm");

                var result = await _userService.DeleteAccountAsync(
                    CurrentSession.LoggedInUser.UserId, password);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.WriteSuccess(result.SuccessMessage);
                    ConsoleUI.PressEnterToContinue();
                    CurrentSession.Logout();
                }
            }
        }
    }
}
