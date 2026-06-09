using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Chat;
using ProjectManagement.BusinessLogics.Dashboard;
using ProjectManagement.BusinessLogics.Projects;
using ProjectManagement.BusinessLogics.ProjectNotes;
using ProjectManagement.BusinessLogics.Sprints;
using ProjectManagement.BusinessLogics.Reports;
using ProjectManagement.BusinessLogics.Tasks;
using ProjectManagement.BusinessLogics.Users;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class UserMenu
    {
        private readonly AuthPanel _authPanel;
        private readonly UserPanel _userPanel;
        private readonly ProjectPanel _projectPanel;
        private readonly TaskPanel _taskPanel;
        private readonly ChatPanel _chatPanel;
        private readonly ChatService _chatService;
        private readonly ReportPanel _reportPanel;
        private readonly DashboardPanel _dashboardPanel;
        private readonly SprintPanel _sprintPanel;
        private readonly ProjectNotePanel _projectNotePanel;

        public UserMenu(
            AuthPanel authPanel,
            UserPanel userPanel,
            ProjectPanel projectPanel,
            TaskPanel taskPanel,
            ChatPanel chatPanel,
            ChatService chatService,
            ReportPanel reportPanel,
            DashboardPanel dashboardPanel,
            SprintPanel sprintPanel,
            ProjectNotePanel projectNotePanel)
        {
            _authPanel = authPanel;
            _userPanel = userPanel;
            _projectPanel = projectPanel;
            _taskPanel = taskPanel;
            _chatPanel = chatPanel;
            _chatService = chatService;
            _reportPanel = reportPanel;
            _dashboardPanel = dashboardPanel;
            _sprintPanel = sprintPanel;
            _projectNotePanel = projectNotePanel;
        }

        public async Task ShowAsync()
        {
            ConsoleUI.DrawHeader($"Welcome, {CurrentSession.LoggedInUser?.UserUsername}");

            ConsoleUI.DrawMenuItem("1", "Workspace");
            ConsoleUI.DrawMenuItem("2", "Profile");
            ConsoleUI.DrawMenuItem("3", "Projects");
            ConsoleUI.DrawMenuItem("4", "Tasks");
            ConsoleUI.DrawMenuItem("5", "Sprints");
            ConsoleUI.DrawMenuItem("6", "Chat");
            ConsoleUI.DrawMenuItem("7", "Reports");
            ConsoleUI.DrawMenuItemExit("0", "Logout");

            string choice = ConsoleUI.Choice();

            switch (choice)
            {
                case "1":
                    {
                        await new MyWorkMenu(_dashboardPanel).ShowAsync();
                        break;
                    }
                case "2":
                    {
                        await new ProfileMenu(_userPanel).ShowAsync();
                        break;
                    }
                case "3":
                    {
                        await new ProjectMenu(_projectPanel, _chatService, _projectNotePanel).ShowAsync();
                        break;
                    }
                case "4":
                    {
                        await new TaskMenu(_taskPanel).ShowAsync();
                        break;
                    }
                case "5":
                    {
                        await new SprintMenu(_sprintPanel).ShowAsync();
                        break;
                    }
                case "6":
                    {
                        await new ChatMenu(_chatPanel).ShowAsync();
                        break;
                    }
                case "7":
                    {
                        await new ReportsMenu(_reportPanel).ShowAsync();
                        break;
                    }
                case "0":
                    {
                        _authPanel.Logout();
                        break;
                    }
                default:
                    ConsoleUI.WriteWarning("Invalid option.");
                    ConsoleUI.PressEnterToGoBack();
                    break;
            }
        }
    }
}
