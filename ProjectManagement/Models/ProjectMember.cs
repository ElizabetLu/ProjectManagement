using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class ProjectMember
{
    public int ProjectMemberId { get; set; }
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public ProjectMemberRole ProjectMemberRole { get; set; } = ProjectMemberRole.Developer;

    public Project? Project { get; set; }
    public User? User { get; set; }
}
