using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class Project
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string? ProjectDescription { get; set; }
    public int OwnerId { get; set; }
    public ProjectStatus ProjectStatus { get; set; }
    public DateTime ProjectCreatedAt { get; set; }
    public bool ProjectIsDeleted { get; set; }

    public User? Owner { get; set; }
    public List<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
    public List<ProjectTask> ProjectTasks { get; set; } = new List<ProjectTask>();
    public List<ChatGroup> ChatGroups { get; set; } = new();
    public List<Sprint> Sprints { get; set; } = new();
    public List<ProjectNote> ProjectNotes { get; set; } = new();
}
