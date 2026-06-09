using ProjectManagement.BusinessLogics.Admin;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class AdminSettingsMenu
    {
        private readonly AdminPanel _adminPanel;

        public AdminSettingsMenu(AdminPanel adminPanel)
        {
            _adminPanel = adminPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader("Settings", isAdmin: true);

                ConsoleUI.DrawMenuItem("1", "View Settings");
                ConsoleUI.DrawMenuItem("2", "Change Password");
                ConsoleUI.DrawMenuItem("3", "Delete Account");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _adminPanel.ViewSettingsAsync();
                            break;
                        }
                    case "2":
                        {
                            await _adminPanel.ChangePasswordAsync();
                            break;
                        }
                    case "3":
                        {
                            await _adminPanel.DeleteAccountAsync();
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
