using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Chat;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class ChatMenu
    {
        private readonly ChatPanel _chatPanel;

        public ChatMenu(ChatPanel chatPanel)
        {
            _chatPanel = chatPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Chat");

                ConsoleUI.DrawMenuItem("1", "View Private Chat");
                ConsoleUI.DrawMenuItem("2", "Send Private Message");
                ConsoleUI.DrawMenuItem("3", "Open Private Chat with Polling");
                ConsoleUI.DrawMenuItem("4", "View My Groups");
                ConsoleUI.DrawMenuItem("5", "Send Group Message");
                ConsoleUI.DrawMenuItem("6", "Open Group Chat with Polling");
                ConsoleUI.DrawMenuItem("7", "View Unread Messages");
                ConsoleUI.DrawMenuItem("8", "Mark Messages as Read");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _chatPanel.ViewPrivateConversationAsync();
                            break;
                        }
                    case "2":
                        {
                            await _chatPanel.SendPrivateMessageAsync();
                            break;
                        }
                    case "3":
                        {
                            await _chatPanel.OpenPrivateChatWithPollingAsync();
                            break;
                        }
                    case "4":
                        {
                            await _chatPanel.ViewMyGroupsAsync();
                            break;
                        }
                    case "5":
                        {
                            await _chatPanel.SendGroupMessageAsync();
                            break;
                        }
                    case "6":
                        {
                            await _chatPanel.OpenGroupChatWithPollingAsync();
                            break;
                        }
                    case "7":
                        {
                            await _chatPanel.ViewUnreadMessagesAsync();
                            break;
                        }
                    case "8":
                        {
                            await _chatPanel.MarkMessagesAsReadAsync();
                            break;
                        }
                    case "0":
                        {
                            isRunning = false;
                            break;
                        }
                    default:
                        ConsoleUI.WriteWarning("Invalid option.");
                        ConsoleUI.PressEnterToContinue();
                        break;
                }
            }
        }
    }
}
