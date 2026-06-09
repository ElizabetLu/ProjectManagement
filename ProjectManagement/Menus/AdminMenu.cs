using ProjectManagement.BusinessLogics.Admin;
using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class AdminMenu
    {
        private readonly AdminPanel _adminPanel;
        private readonly AuthPanel _authPanel;

        public AdminMenu(AdminPanel adminPanel, AuthPanel authPanel)
        {
            _adminPanel = adminPanel;
            _authPanel = authPanel;
        }

        public async Task ShowAsync()
        {
            ConsoleUI.DrawHeader("Admin Panel", isAdmin: true);
            ConsoleUI.DrawMenuItem("1", "My Profile", ConsoleUI.Admin, ConsoleUI.Info);
            ConsoleUI.DrawMenuItem("2", "Settings", ConsoleUI.Admin, ConsoleUI.Info);
            ConsoleUI.DrawMenuItem("3", "Admin Actions", ConsoleUI.Admin, ConsoleUI.Info);
            ConsoleUI.DrawMenuItem("4", "Logs & Reports", ConsoleUI.Admin, ConsoleUI.Info);
            ConsoleUI.DrawMenuItemExit("0", "Logout");

            string choice = ConsoleUI.Choice();

            switch (choice)
            {
                case "1":
                    {
                        await ShowProfileMenuAsync();
                        break;
                    }
                case "2":
                    {
                        await new AdminSettingsMenu(_adminPanel).ShowAsync();
                        break;
                    }
                case "3":
                    {
                        await ShowActionsMenuAsync();
                        break;
                    }
                case "4":
                    {
                        await ShowLogsMenuAsync();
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

        private async Task ShowProfileMenuAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Profile", isAdmin: true);

                ConsoleUI.DrawMenuItem("1", "View My Profile");
                ConsoleUI.DrawMenuItem("2", "Edit My Profile");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _adminPanel.ViewMyProfileAsync();
                            break;
                        }
                    case "2":
                        {
                            await _adminPanel.EditProfileAsync();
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

        private async Task ShowActionsMenuAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Actions", isAdmin: true);

                ConsoleUI.DrawMenuItem("1", "View All Users");
                ConsoleUI.DrawMenuItem("2", "Block User", ConsoleUI.Accent, ConsoleUI.Accent);
                ConsoleUI.DrawMenuItem("3", "Unblock User", ConsoleUI.Accent, ConsoleUI.Accent);
                ConsoleUI.DrawMenuItem("4", "Delete User", ConsoleUI.Accent, ConsoleUI.Accent);
                ConsoleUI.DrawMenuItem("5", "Delete ALL Users", ConsoleUI.Accent, ConsoleUI.Accent);
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _adminPanel.ViewAllUsersAsync();
                            break;
                        }
                    case "2":
                        {
                            await _adminPanel.BlockUserAsync();
                            break;
                        }
                    case "3":
                        {
                            await _adminPanel.UnblockUserAsync();
                            break;
                        }
                    case "4":
                        {
                            await _adminPanel.DeleteUserAsync();
                            break;
                        }
                    case "5":
                        {
                            await _adminPanel.DeleteAllUsersAsync();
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

        private async Task ShowLogsMenuAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername} Panel - Logs & Reports", isAdmin: true);

                ConsoleUI.DrawMenuItem("1", "View Activity Logs");
                ConsoleUI.DrawMenuItem("2", "View Reports");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _adminPanel.ViewActivityLogsAsync();
                            break;
                        }
                    case "2":
                        {
                            await _adminPanel.ViewReportsAsync();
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
