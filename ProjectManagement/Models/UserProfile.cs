namespace ProjectManagement.Models;

public class UserProfile
{
    public int UserProfileId { get; set; }
    public int UserId { get; set; }
    public string UserProfileFirstName { get; set; } = string.Empty;
    public string UserProfileLastName { get; set; } = string.Empty;
    public string UserProfileRole { get; set; } = string.Empty;
    public User? User { get; set; }
}
