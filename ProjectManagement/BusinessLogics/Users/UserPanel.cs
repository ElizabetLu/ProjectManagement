using ProjectManagement.UI;
using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.BusinessLogics.Users
{
    public class UserPanel
    {
        private readonly UserService _userService;

        public UserPanel(UserService userService)
        {
            _userService = userService;
        }

        public async Task ViewMyProfileAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Profile");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteLine("You are not logged in.", ConsoleUI.Primary);
            }
            else
            {
                var result = await _userService.GetUserByIdAsync(CurrentSession.LoggedInUser.UserId);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                }
                else
                {
                    ConsoleUI.Yellow($"Username:     {result.User!.UserUsername}");
                    ConsoleUI.Yellow($"Email:        {result.User.UserEmail}");
                    ConsoleUI.Yellow($"Role:         {(result.User.UserRole == UserRole.Admin ? "Admin" : "User")}");
                    ConsoleUI.Yellow($"First Name:   {result.User.UserProfile?.UserProfileFirstName ?? "-"}");
                    ConsoleUI.Yellow($"Last Name:    {result.User.UserProfile?.UserProfileLastName ?? "-"}");
                    ConsoleUI.Yellow($"Job Role:     {result.User.UserProfile?.UserProfileRole ?? "-"}");
                    ConsoleUI.Yellow($"Member Since: {result.User.UserCreatedAt:yyyy-MM-dd}");
                }
            }

            ConsoleUI.PressEnterToGoBack();
        }

        public async Task EditProfileAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Profile");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string newUsername = ConsoleUI.Prompt("New Username (leave blank to keep current)");

                bool usernameOk = true;

                if (!string.IsNullOrWhiteSpace(newUsername))
                {
                    var usernameResult = await _userService.UpdateUsernameAsync(
                        CurrentSession.LoggedInUser.UserId, newUsername);

                    if (usernameResult.IsError)
                    {
                        ConsoleUI.WriteError(usernameResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                        usernameOk = false;
                    }
                    else
                    {
                        CurrentSession.LoggedInUser.UserUsername = newUsername;
                        ConsoleUI.WriteSuccess(usernameResult.SuccessMessage);
                    }
                }

                if (usernameOk)
                {
                    string firstName = ConsoleUI.Prompt("First Name");
                    string lastName = ConsoleUI.Prompt("Last Name");
                    string bio = ConsoleUI.Prompt("Role (Team Lead, Product Manager, Developer, Designer, Tester)");
                    string newEmail = ConsoleUI.Prompt("New Email (leave blank to keep current)");

                    if (string.IsNullOrWhiteSpace(bio))
                    {
                        ConsoleUI.WriteError("Role is required.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var profileResult = await _userService.UpdateProfileAsync(
                            CurrentSession.LoggedInUser.UserId, firstName, lastName, bio);

                        if (profileResult.IsError)
                        {
                            ConsoleUI.WriteError(profileResult.ErrorMessage);
                        }
                        else
                        {
                            ConsoleUI.WriteSuccess(profileResult.SuccessMessage);
                        }

                        if (!string.IsNullOrWhiteSpace(newEmail))
                        {
                            var emailResult = await _userService.ChangeEmailAsync(
                                CurrentSession.LoggedInUser.UserId, newEmail);

                            if (emailResult.IsError)
                            {
                                ConsoleUI.WriteError(emailResult.ErrorMessage);
                            }
                            else
                            {
                                ConsoleUI.WriteSuccess(emailResult.SuccessMessage);
                            }
                        }

                        ConsoleUI.PressEnterToContinue();
                    }
                }
            }
        }

        public async Task ChangePasswordAsync()
        {
            ConsoleUI.DrawHeader("Change Password");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string currentPassword = ConsoleUI.Prompt("Current Password");
                string newPassword = ConsoleUI.Prompt("New Password");

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ConsoleUI.WriteError("New password cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _userService.ChangePasswordAsync(
                        CurrentSession.LoggedInUser.UserId, currentPassword, newPassword);

                    if (result.IsError)
                    {
                        ConsoleUI.WriteError(result.ErrorMessage);
                    }
                    else
                    {
                        ConsoleUI.WriteSuccess(result.SuccessMessage);
                    }

                    ConsoleUI.PressEnterToContinue();
                }
            }
        }

        public async Task ChangeEmailAsync()
        {
            ConsoleUI.DrawHeader("Change Email");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string newEmail = ConsoleUI.Prompt("New Email");

                if (string.IsNullOrWhiteSpace(newEmail))
                {
                    ConsoleUI.WriteError("Email cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var result = await _userService.ChangeEmailAsync(
                        CurrentSession.LoggedInUser.UserId, newEmail);

                    if (result.IsError)
                    {
                        ConsoleUI.WriteError(result.ErrorMessage);
                    }
                    else
                    {
                        ConsoleUI.WriteSuccess(result.SuccessMessage);
                    }

                    ConsoleUI.PressEnterToContinue();
                }
            }
        }

        public async Task DeleteAccountAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Settings");
            ConsoleUI.WriteWarning("This will permanently delete your account and all your data.");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string password = ConsoleUI.Prompt("Enter your password to confirm");

                var result = await _userService.DeleteAccountAsync(
                    CurrentSession.LoggedInUser.UserId, password);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    ConsoleUI.WriteSuccess(result.SuccessMessage);
                    ConsoleUI.PressEnterToContinue();
                    CurrentSession.Logout();
                }
            }
        }

        public async Task EditSettingsAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Settings");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string currentPassword = ConsoleUI.Prompt("Current Password");
                string newPassword = ConsoleUI.Prompt("New Password (leave blank to keep current)");
                string pollInput = ConsoleUI.Prompt("Polling interval in seconds (e.g. 3)");

                int pollingSeconds = ConsoleUI.ReadInt(pollInput, 3);

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    var passwordResult = await _userService.ChangePasswordAsync(
                        CurrentSession.LoggedInUser.UserId, currentPassword, newPassword);

                    if (passwordResult.IsError)
                    {
                        ConsoleUI.WriteError(passwordResult.ErrorMessage);
                    }
                    else
                    {
                        ConsoleUI.WriteSuccess(passwordResult.SuccessMessage);
                    }
                }

                var result = await _userService.UpdateUserSettingsJsonAsync(
                    CurrentSession.LoggedInUser.UserId, pollingSeconds);

                if (result.IsError)
                {
                    ConsoleUI.WriteError(result.ErrorMessage);
                }
                else
                {
                    ConsoleUI.WriteSuccess(result.SuccessMessage);
                }

                ConsoleUI.PressEnterToContinue();
            }
        }

        public async Task ViewSettingsAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Settings");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                int pollingSeconds = await _userService.GetPollingSecondsForUserAsync(CurrentSession.LoggedInUser.UserId);
                var user = await _userService.GetUserByIdAsync(CurrentSession.LoggedInUser.UserId);

                ConsoleUI.Yellow($"Password:        {user.User?.UserPassword ?? "-"}");
                ConsoleUI.Yellow($"Polling Seconds: {pollingSeconds}");

                ConsoleUI.PressEnterToGoBack();
            }
        }
    }
}
