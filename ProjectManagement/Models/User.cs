using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class User
{
    public int UserId { get; set; }
    public string UserUsername { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public UserRole UserRole { get; set; }
    public bool UserIsBlocked { get; set; }
    public DateTime UserCreatedAt { get; set; }
    public string? UserSettingsJson { get; set; }

    public UserProfile? UserProfile { get; set; }
    public List<Project> OwnedProjects { get; set; } = new List<Project>();
    public List<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
    public List<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
}
