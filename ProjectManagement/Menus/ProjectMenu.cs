using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Projects;
using ProjectManagement.BusinessLogics.ProjectNotes;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class ProjectMenu
    {
        private readonly ProjectPanel _projectPanel;
        private readonly ChatService _chatService;
        private readonly ProjectNotePanel _projectNotePanel;

        public ProjectMenu(ProjectPanel projectPanel, ChatService chatService, ProjectNotePanel projectNotePanel)
        {
            _projectPanel = projectPanel;
            _chatService = chatService;
            _projectNotePanel = projectNotePanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Projects");

                ConsoleUI.DrawMenuItem("1", "View My Projects");
                ConsoleUI.DrawMenuItem("2", "Create Project");
                ConsoleUI.DrawMenuItem("3", "View Project Members");
                ConsoleUI.DrawMenuItem("4", "Add Member to Project");
                ConsoleUI.DrawMenuItem("5", "Remove Member from Project");
                ConsoleUI.DrawMenuItem("6", "Change Project Status");
                ConsoleUI.DrawMenuItem("7", "Add Member to Group Chat");
                ConsoleUI.DrawMenuItem("8", "Project Notes");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _projectPanel.ViewMyProjectsAsync();
                            break;
                        }
                    case "2":
                        {
                            await _projectPanel.CreateProjectAsync();
                            break;
                        }
                    case "3":
                        {
                            await _projectPanel.ViewProjectMembersAsync();
                            break;
                        }
                    case "4":
                        {
                            await _projectPanel.AddMemberAsync();
                            break;
                        }
                    case "5":
                        {
                            await _projectPanel.RemoveMemberAsync();
                            break;
                        }
                    case "6":
                        {
                            await _projectPanel.ChangeProjectStatusAsync();
                            break;
                        }
                    case "7":
                        {
                            await _projectPanel.AddMemberToGroupAsync(_chatService);
                            break;
                        }
                    case "8":
                        {
                            await new ProjectNotesMenu(_projectNotePanel).ShowAsync();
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
    }
}
