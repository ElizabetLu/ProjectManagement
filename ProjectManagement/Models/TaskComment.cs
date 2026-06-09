namespace ProjectManagement.Models;

public class TaskComment
{
    public int TaskCommentId { get; set; }
    public int ProjectTaskId { get; set; }
    public int UserId { get; set; }
    public string TaskCommentText { get; set; } = string.Empty;
    public DateTime TaskCommentCreatedAt { get; set; }

    public bool TaskCommentIsDeleted { get; set; }

    public ProjectTask? ProjectTask { get; set; }
    public User? User { get; set; }
}
