using ProjectManagement.BusinessLogics.Admin;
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

namespace ProjectManagement.Menus
{
    public class MainMenu
    {
        private readonly AuthPanel _authPanel;
        private readonly UserPanel _userPanel;
        private readonly ProjectPanel _projectPanel;
        private readonly TaskPanel _taskPanel;
        private readonly ChatPanel _chatPanel;
        private readonly ChatService _chatService;
        private readonly AdminPanel _adminPanel;
        private readonly ReportPanel _reportPanel;
        private readonly DashboardPanel _dashboardPanel;
        private readonly SprintPanel _sprintPanel;
        private readonly ProjectNotePanel _projectNotePanel;

        public MainMenu()
        {
            var authService = new AuthService();
            var userService = new UserService();
            var projectService = new ProjectService();
            var taskService = new TaskService(projectService);
            var chatService = new ChatService();
            var adminService = new AdminService(userService);
            var reportService = new ReportService();
            var dashboardService = new DashboardService();
            var sprintService = new SprintService();
            var noteService = new ProjectNoteService();

            _chatService = chatService;
            _authPanel = new AuthPanel(authService);
            _userPanel = new UserPanel(userService);
            _projectPanel = new ProjectPanel(projectService, userService);
            _projectNotePanel = new ProjectNotePanel(noteService, projectService);
            _sprintPanel = new SprintPanel(sprintService, projectService);
            _taskPanel = new TaskPanel(taskService, projectService);
            _chatPanel = new ChatPanel(chatService, userService);
            _adminPanel = new AdminPanel(adminService, reportService, userService);
            _reportPanel = new ReportPanel(reportService);
            _dashboardPanel = new DashboardPanel(dashboardService, taskService);
        }

        public async Task StartAsync()
        {
            while (true)
            {
                Console.Clear();

                if (!CurrentSession.IsLoggedIn)
                {
                    await new AuthMenu(_authPanel).ShowAsync();
                }
                else if (CurrentSession.IsAdmin)
                {
                    await new AdminMenu(_adminPanel, _authPanel).ShowAsync();
                }
                else
                {
                    await new UserMenu(
                        _authPanel,
                        _userPanel,
                        _projectPanel,
                        _taskPanel,
                        _chatPanel,
                        _chatService,
                        _reportPanel,
                        _dashboardPanel,
                        _sprintPanel,
                        _projectNotePanel
                    ).ShowAsync();
                }
            }
        }
    }
}
