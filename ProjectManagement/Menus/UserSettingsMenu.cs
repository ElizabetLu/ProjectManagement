using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Users;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class UserSettingsMenu
    {
        private readonly UserPanel _userPanel;

        public UserSettingsMenu(UserPanel userPanel)
        {
            _userPanel = userPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Settings");
                ConsoleUI.DrawMenuItem("1", "View Settings");
                ConsoleUI.DrawMenuItem("2", "Edit Settings");
                ConsoleUI.DrawMenuItem("3", "Delete Account");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _userPanel.ViewSettingsAsync();
                            break;
                        }
                    case "2":
                        {
                            await _userPanel.EditSettingsAsync();
                            break;
                        }
                    case "3":
                        {
                            await _userPanel.DeleteAccountAsync();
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
