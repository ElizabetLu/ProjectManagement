namespace ProjectManagement.Models;

public class ChatGroup
{
    public int ChatGroupId { get; set; }
    public string ChatGroupName { get; set; } = string.Empty;
    public int? ProjectId { get; set; }
    public int CreatedByUserId { get; set; }

    public Project? Project { get; set; }
    public User? CreatedByUser { get; set; }
    public List<ChatGroupMember> ChatGroupMembers { get; set; } = new List<ChatGroupMember>();
    public List<GroupMessage> GroupMessages { get; set; } = new List<GroupMessage>();
}
