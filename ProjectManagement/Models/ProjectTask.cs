using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class ProjectTask
{
    public int ProjectTaskId { get; set; }
    public int ProjectId { get; set; }
    public int? AssignedUserId { get; set; }
    public string ProjectTaskTitle { get; set; } = string.Empty;
    public string? ProjectTaskDescription { get; set; }
    public ProjectTaskStatus ProjectTaskStatus { get; set; }
    public ProjectTaskPriority ProjectTaskPriority { get; set; }
    public DateTime? ProjectTaskDeadline { get; set; }
    public DateTime ProjectTaskCreatedAt { get; set; }
    public int? SprintId { get; set; }
    public bool ProjectTaskIsDeleted { get; set; }

    public Project? Project { get; set; }
    public Sprint? Sprint { get; set; }
    public User? AssignedUser { get; set; }
    public List<TaskComment> TaskComments { get; set; } = new();
}
