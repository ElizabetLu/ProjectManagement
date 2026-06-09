using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.BusinessLogics.Auth
{
    public class AuthPanel
    {
        private readonly AuthService _authService;

        public AuthPanel(AuthService authService)
        {
            _authService = authService;
        }

        public async Task RegisterAsync()
        {
            ConsoleUI.DrawHeader("Create Account");

            string username = ConsoleUI.Prompt("Username");
            string email = ConsoleUI.Prompt("Email");
            string password = ConsoleUI.Prompt("Password");
            string firstName = ConsoleUI.Prompt("First Name");
            string lastName = ConsoleUI.Prompt("Last Name");
            string role = ConsoleUI.Prompt("Role (Team Lead, Product Manager, Developer, Designer, Tester)");

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email)
                || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                ConsoleUI.WriteError("Username, email, password and role are required.");
            }
            else
            {
                var result = await _authService.RegisterAsync(username, password, email, firstName, lastName, role);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                }
                else
                {
                    ConsoleUI.WriteSuccess(result.SuccessMessage);
                }
            }

            ConsoleUI.PressEnterToContinue();
        }

        public async Task LoginAsync()
        {
            ConsoleUI.DrawHeader("Login");

            string username = ConsoleUI.Prompt("Username");
            string password = ConsoleUI.Prompt("Password");

            var result = await _authService.LoginAsync(username, password);

            if (result.IsError)
            {
                ConsoleUI.WriteError(result.ErrorMessage);
                ConsoleUI.PressEnterToContinue();
            }
            else
            {
                CurrentSession.SetUser(result.LoggedInUser!);
                ConsoleUI.WriteSuccess($"Welcome back, {result.LoggedInUser!.UserUsername}!");
                ConsoleUI.PressEnterToContinue();
            }
        }

        public void Logout()
        {
            CurrentSession.Logout();
            ConsoleUI.WriteSuccess("You have been logged out.");
            ConsoleUI.PressEnterToContinue();
        }
    }
}
