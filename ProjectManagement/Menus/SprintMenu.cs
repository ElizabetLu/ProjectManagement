using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Sprints;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class SprintMenu
    {
        private readonly SprintPanel _sprintPanel;

        public SprintMenu(SprintPanel sprintPanel)
        {
            _sprintPanel = sprintPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Sprints");

                ConsoleUI.DrawMenuItem("1", "Create Sprint");
                ConsoleUI.DrawMenuItem("2", "View Project Sprints");
                ConsoleUI.DrawMenuItem("3", "View Sprint Progress");
                ConsoleUI.DrawMenuItem("4", "Change Sprint Status");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _sprintPanel.CreateSprintAsync();
                            break;
                        }
                    case "2":
                        {
                            await _sprintPanel.ViewProjectSprintsAsync();
                            break;
                        }
                    case "3":
                        {
                            await _sprintPanel.ViewSprintProgressAsync();
                            break;
                        }
                    case "4":
                        {
                            await _sprintPanel.ChangeSprintStatusAsync();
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
