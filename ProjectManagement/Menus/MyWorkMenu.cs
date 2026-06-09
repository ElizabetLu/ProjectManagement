using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Dashboard;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class MyWorkMenu
    {
        private readonly DashboardPanel _dashboardPanel;

        public MyWorkMenu(DashboardPanel dashboardPanel)
        {
            _dashboardPanel = dashboardPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Workspace");

                ConsoleUI.DrawMenuItem("1", "Dashboard");
                ConsoleUI.DrawMenuItem("2", "My Overdue Tasks");
                ConsoleUI.DrawMenuItem("3", "Tasks Due Today");
                ConsoleUI.DrawMenuItem("4", "Tasks Due This Week");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _dashboardPanel.ViewDashboardAsync();
                            break;
                        }
                    case "2":
                        {
                            await _dashboardPanel.ViewOverdueTasksAsync();
                            break;
                        }
                    case "3":
                        {
                            await _dashboardPanel.ViewTasksDueTodayAsync();
                            break;
                        }
                    case "4":
                        {
                            await _dashboardPanel.ViewTasksDueThisWeekAsync();
                            break;
                        }
                    case "0":
                        {
                            isRunning = false;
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
}
