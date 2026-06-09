namespace ProjectManagement.Models;

public class PrivateMessage
{
    public int PrivateMessageId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string PrivateMessageText { get; set; } = string.Empty;
    public DateTime PrivateMessageSentAt { get; set; }
    public bool PrivateMessageIsRead { get; set; }

    public bool PrivateMessageIsDeleted { get; set; }

    public User? Sender { get; set; }
    public User? Receiver { get; set; }
}
