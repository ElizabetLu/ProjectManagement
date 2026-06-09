using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.BusinessLogics.Auth
{
    public static class CurrentSession
    {
        public static User? LoggedInUser { get; private set; }

        public static bool IsLoggedIn
        {
            get
            {
                return LoggedInUser != null;
            }
        }

        public static bool IsAdmin
        {
            get
            {
                return LoggedInUser?.UserRole == UserRole.Admin;
            }
        }

        public static void SetUser(User user)
        {
            LoggedInUser = user;
        }

        public static void Logout()
        {
            LoggedInUser = null;
        }
    }
}
