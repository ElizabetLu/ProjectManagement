using ProjectManagement.Dictionaries;

namespace ProjectManagement.Models;

public class Sprint
{
    public int SprintId { get; set; }
    public int ProjectId { get; set; }
    public string SprintName { get; set; } = string.Empty;
    public string? SprintGoal { get; set; }
    public DateTime SprintStartDate { get; set; }
    public DateTime SprintEndDate { get; set; }
    public SprintStatus SprintStatus { get; set; } = SprintStatus.Planned;

    public Project? Project { get; set; }
    public List<ProjectTask> ProjectTasks { get; set; } = new();
}
