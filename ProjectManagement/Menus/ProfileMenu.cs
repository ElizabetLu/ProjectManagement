using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Users;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class ProfileMenu
    {
        private readonly UserPanel _userPanel;

        public ProfileMenu(UserPanel userPanel)
        {
            _userPanel = userPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Profile");

                ConsoleUI.DrawMenuItem("1", "View Profile");
                ConsoleUI.DrawMenuItem("2", "Edit Profile");
                ConsoleUI.DrawMenuItem("3", "Settings");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _userPanel.ViewMyProfileAsync();
                            break;
                        }
                    case "2":
                        {
                            await _userPanel.EditProfileAsync();
                            break;
                        }
                    case "3":
                        {
                            await new UserSettingsMenu(_userPanel).ShowAsync();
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
