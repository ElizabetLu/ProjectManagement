namespace ProjectManagement.Models;

public class GroupMessage
{
    public int GroupMessageId { get; set; }
    public int ChatGroupId { get; set; }
    public int SenderId { get; set; }
    public string GroupMessageText { get; set; } = string.Empty;
    public DateTime GroupMessageSentAt { get; set; }

    public bool GroupMessageIsDeleted { get; set; }

    public ChatGroup? ChatGroup { get; set; }
    public User? Sender { get; set; }
}
