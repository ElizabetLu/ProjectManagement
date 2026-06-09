namespace ProjectManagement.Models;

public class ChatGroupMember
{
    public int ChatGroupMemberId { get; set; }
    public int ChatGroupId { get; set; }
    public int UserId { get; set; }

    public ChatGroup? ChatGroup { get; set; }
    public User? User { get; set; }
}
