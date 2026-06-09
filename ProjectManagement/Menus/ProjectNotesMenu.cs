using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.ProjectNotes;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class ProjectNotesMenu
    {
        private readonly ProjectNotePanel _projectNotePanel;

        public ProjectNotesMenu(ProjectNotePanel projectNotePanel)
        {
            _projectNotePanel = projectNotePanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Notes");

                ConsoleUI.DrawMenuItem("1", "Create Note");
                ConsoleUI.DrawMenuItem("2", "View Notes");
                ConsoleUI.DrawMenuItem("3", "Edit Note");
                ConsoleUI.DrawMenuItem("4", "Delete Note");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _projectNotePanel.CreateNoteAsync();
                            break;
                        }
                    case "2":
                        {
                            await _projectNotePanel.ViewNotesAsync();
                            break;
                        }
                    case "3":
                        {
                            await _projectNotePanel.EditNoteAsync();
                            break;
                        }
                    case "4":
                        {
                            await _projectNotePanel.DeleteNoteAsync();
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
