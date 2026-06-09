namespace ProjectManagement.Models;

public class ProjectNote
{
    public int ProjectNoteId { get; set; }
    public int ProjectId { get; set; }
    public int CreatedByUserId { get; set; }
    public string ProjectNoteTitle { get; set; } = string.Empty;
    public string ProjectNoteContent { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Project? Project { get; set; }
    public User? CreatedByUser { get; set; }
}
