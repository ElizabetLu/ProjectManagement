using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class AuthService
    {
        public class RegisterResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
            public User? NewUser { get; set; }
        }

        public class LoginResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
            public User? LoggedInUser { get; set; }
        }

        public async Task<RegisterResult> RegisterAsync(string username, string password, string email, 
            string firstName, string lastName, string role)
        {
            using (var dbContext = new AppDbContext())
            {
                RegisterResult result = new RegisterResult();

                bool usernameExists = await dbContext.Users.AnyAsync(u => u.UserUsername == username);
                bool emailExists = await dbContext.Users.AnyAsync(u => u.UserEmail == email);

                if (usernameExists)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Username already exists.";
                }
                else if (emailExists)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Email already exists.";
                }
                else
                {
                    UserRole userRole = UserRole.User;

                    if (role.Trim().ToLower() == "admin")
                    {
                        userRole = UserRole.Admin;
                    }

                    User user = new User
                    {
                        UserUsername = username,
                        UserPassword = password,
                        UserEmail = email,
                        UserRole = userRole,
                        UserIsBlocked = false,
                        UserCreatedAt = DateTime.Now,
                        UserSettingsJson = "{\"pollingSeconds\":3}"
                    };

                    await dbContext.Users.AddAsync(user);
                    await dbContext.SaveChangesAsync();

                    UserProfile profile = new UserProfile
                    {
                        UserId = user.UserId,
                        UserProfileFirstName = firstName,
                        UserProfileLastName = lastName,
                        UserProfileRole = role
                    };

                    ActivityLog log = new ActivityLog
                    {
                        UserId = user.UserId,
                        ActivityLogType = ActivityType.Register,
                        ActivityLogDescription = "User " + username + " registered",
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.UserProfiles.AddAsync(profile);
                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();

                    result.SuccessMessage = "Registration successful!";
                    result.NewUser = await dbContext.Users
                        .Include(u => u.UserProfile)
                        .FirstOrDefaultAsync(u => u.UserId == user.UserId);
                }

                return result;
            }
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            using (var dbContext = new AppDbContext())
            {
                LoginResult result = new LoginResult();

                User? user = await dbContext.Users
                    .Include(u => u.UserProfile)
                    .FirstOrDefaultAsync(u => u.UserUsername == username && u.UserPassword == password);

                if (user == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Invalid username or password.";
                }
                else if (user.UserIsBlocked)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Your account has been blocked.";
                }
                else
                {
                    ActivityLog log = new ActivityLog
                    {
                        UserId = user.UserId,
                        ActivityLogType = ActivityType.Login,
                        ActivityLogDescription = "User " + username + " logged in",
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();

                    result.SuccessMessage = $"Welcome, {username}!";
                    result.LoggedInUser = user;
                }

                return result;
            }
        }
    }
}
