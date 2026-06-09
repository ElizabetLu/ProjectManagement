using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Reports;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class ReportsMenu
    {
        private readonly ReportPanel _reportPanel;

        public ReportsMenu(ReportPanel reportPanel)
        {
            _reportPanel = reportPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Reports");

                ConsoleUI.DrawMenuItem("1", "My Activity");
                ConsoleUI.DrawMenuItem("2", "My Task Summary");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _reportPanel.ViewMyActivityAsync();
                            break;
                        }
                    case "2":
                        {
                            await _reportPanel.ViewMyTaskSummaryAsync();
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
