using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class AuthMenu
    {
        private readonly AuthPanel _authPanel;

        public AuthMenu(AuthPanel authPanel)
        {
            _authPanel = authPanel;
        }

        public async Task ShowAsync()
        {
            ConsoleUI.DrawLogo();

            ConsoleUI.DrawMenuItem("1", "Register");
            ConsoleUI.DrawMenuItem("2", "Login");
            ConsoleUI.DrawMenuItemExit("0", "Exit");

            string choice = ConsoleUI.Choice();

            switch (choice)
            {
                case "1":
                    {
                        await _authPanel.RegisterAsync();
                        break;
                    }
                case "2":
                    {
                        await _authPanel.LoginAsync();
                        break;
                    }
                case "0":
                    {
                        Environment.Exit(0);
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
