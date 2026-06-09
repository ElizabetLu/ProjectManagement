using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class ActivityLog
{
    public int ActivityLogId { get; set; }
    public int UserId { get; set; }
    public ActivityType ActivityLogType { get; set; }
    public string? ActivityLogDescription { get; set; }
    public DateTime ActivityLogCreatedAt { get; set; }

    public User? User { get; set; }
}
