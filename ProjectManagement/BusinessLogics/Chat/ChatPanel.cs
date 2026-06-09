using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.BusinessLogics.Chat
{
    public class ChatPanel
    {
        private readonly ChatService _chatService;
        private readonly UserService _userService;

        private const int PageSize = 20;

        public ChatPanel(ChatService chatService, UserService userService)
        {
            _chatService = chatService;
            _userService = userService;
        }

        private async Task ShowAllUsersAsync()
        {
            var allUsers = await _userService.GetAllUsersPagedAsync(1, 1000);

            ConsoleUI.Yellow("  Users:");
            Console.WriteLine();

            foreach (var u in allUsers)
            {
                if (u.UserId != CurrentSession.LoggedInUser!.UserId) // does not show the current log-in user
                {
                    ConsoleUI.Yellow($"  {u.UserUsername}");
                }
            }

            Console.WriteLine();
        }

        private async Task ShowConversationPartnersAsync()
        {
            var partners = await _chatService.GetConversationPartnersAsync(
                CurrentSession.LoggedInUser!.UserId);

            if (partners.Count > 0)
            {
                ConsoleUI.Yellow("  Existing Conversations:");
                Console.WriteLine();

                foreach (var u in partners)
                {
                    ConsoleUI.Yellow($"  {u.UserUsername}");
                }

                Console.WriteLine();
            }
        }

        private async Task ShowMyGroupsAsync()
        {
            var groups = await _chatService.GetMyGroupsAsync(CurrentSession.LoggedInUser!.UserId);

            if (groups.Count > 0)
            {
                ConsoleUI.Yellow("  Your Groups:");
                Console.WriteLine();

                foreach (var g in groups)
                {
                    string projectName = g.Project?.ProjectName ?? "-"; // if no name, then -
                    ConsoleUI.Yellow($"  [{g.ChatGroupId}]  {g.ChatGroupName}  (Project: {projectName})");
                }

                Console.WriteLine();
            }
        }

        public async Task ViewPrivateConversationAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Private Chats");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowConversationPartnersAsync();

                string username = ConsoleUI.Prompt("Username to view conversation with");

                if (string.IsNullOrWhiteSpace(username))
                {
                    ConsoleUI.WriteError("Username cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var userResult = await _chatService.GetUserByUsernameAsync(username);

                    if (userResult.IsError)
                    {
                        ConsoleUI.WriteError(userResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var otherUser = userResult.User!;
                        int pageNumber = 1;
                        bool isRunning = true;

                        while (isRunning)
                        {
                            ConsoleUI.DrawHeader($"Conversation with {otherUser.UserUsername} (Page {pageNumber})");

                            var messages = await _chatService.GetPrivateConversationPagedAsync(
                                CurrentSession.LoggedInUser.UserId, otherUser.UserId, pageNumber, PageSize);

                            if (messages.Count == 0)
                            {
                                ConsoleUI.WriteInfo("No messages yet.");
                            }
                            else
                            {
                                foreach (var msg in messages)
                                {
                                    string readStatus = msg.PrivateMessageIsRead ? "" : "[UNREAD]";
                                    ConsoleUI.Yellow($"  [{msg.PrivateMessageSentAt:HH:mm}]  {msg.Sender?.UserUsername}: {msg.PrivateMessageText}  {readStatus}");
                                    Console.WriteLine();
                                }
                            }

                            ConsoleUI.DrawMenuItem("N", "Next Page");
                            ConsoleUI.DrawMenuItem("P", "Previous Page");
                            ConsoleUI.DrawMenuItemExit();

                            string input = ConsoleUI.Choice();

                            if (input == "0")
                            {
                                isRunning = false;
                            }
                            else if (input.ToUpper() == "N")
                            {
                                pageNumber++;
                            }
                            else if (input.ToUpper() == "P" && pageNumber > 1)
                            {
                                pageNumber--;
                            }
                        }
                    }
                }
            }
        }

        public async Task SendPrivateMessageAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Private Chats");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowAllUsersAsync();

                string username = ConsoleUI.Prompt("Send to (username)");

                if (string.IsNullOrWhiteSpace(username))
                {
                    ConsoleUI.WriteError("Username cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var userResult = await _chatService.GetUserByUsernameAsync(username);

                    if (userResult.IsError)
                    {
                        ConsoleUI.WriteError(userResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        string text = ConsoleUI.Prompt("Message");

                        if (string.IsNullOrWhiteSpace(text))
                        {
                            ConsoleUI.WriteError("Message cannot be empty.");
                            ConsoleUI.PressEnterToGoBack();
                        }
                        else
                        {
                            var result = await _chatService.SendPrivateMessageAsync(
                                CurrentSession.LoggedInUser.UserId, userResult.User!.UserId, text);

                            if (result.IsError)
                            {
                                ConsoleUI.WriteError(result.ErrorMessage);
                            }
                            else
                            {
                                ConsoleUI.WriteSuccess(result.SuccessMessage);
                            }

                            ConsoleUI.PressEnterToContinue();
                        }
                    }
                }
            }
        }

        public async Task OpenPrivateChatWithPollingAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Private Chats (Polling)");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowConversationPartnersAsync();

                string username = ConsoleUI.Prompt("Chat with (username)");

                if (string.IsNullOrWhiteSpace(username))
                {
                    ConsoleUI.WriteError("Username cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var userResult = await _chatService.GetUserByUsernameAsync(username);

                    if (userResult.IsError)
                    {
                        ConsoleUI.WriteError(userResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var otherUser = userResult.User!;

                        int pollingSeconds = await _userService.GetPollingSecondsForUserAsync(
                            CurrentSession.LoggedInUser.UserId);

                        bool chatRunning = true;
                        string currentInput = string.Empty;
                        DateTime nextRefreshTime = DateTime.Now;

                        await DrawPrivatePollingChatAsync(
                            otherUser.UserId,
                            otherUser.UserUsername,
                            pollingSeconds,
                            currentInput);

                        while (chatRunning)
                        {
                            if (Console.KeyAvailable)
                            {
                                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                                if (keyInfo.Key == ConsoleKey.Enter)
                                {
                                    string messageText = currentInput.Trim();

                                    if (messageText.ToLower() == "/exit")
                                    {
                                        chatRunning = false;
                                    }
                                    else if (messageText.ToLower() == "/r")
                                    {
                                        currentInput = string.Empty;

                                        await DrawPrivatePollingChatAsync(
                                            otherUser.UserId,
                                            otherUser.UserUsername,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                    else if (!string.IsNullOrWhiteSpace(messageText))
                                    {
                                        await _chatService.SendPrivateMessageAsync(
                                            CurrentSession.LoggedInUser.UserId,
                                            otherUser.UserId,
                                            messageText);

                                        currentInput = string.Empty;

                                        await DrawPrivatePollingChatAsync(
                                            otherUser.UserId,
                                            otherUser.UserUsername,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                    else
                                    {
                                        currentInput = string.Empty;

                                        await DrawPrivatePollingChatAsync(
                                            otherUser.UserId,
                                            otherUser.UserUsername,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                }
                                else if (keyInfo.Key == ConsoleKey.Backspace)
                                {
                                    if (currentInput.Length > 0)
                                    {
                                        currentInput = currentInput.Substring(0, currentInput.Length - 1);

                                        Console.Write("\b \b");
                                    }
                                }
                                else if (!char.IsControl(keyInfo.KeyChar))
                                {
                                    currentInput += keyInfo.KeyChar;
                                    Console.Write(keyInfo.KeyChar);
                                }
                            }

                            if (DateTime.Now >= nextRefreshTime)
                            {
                                await DrawPrivatePollingChatAsync(
                                    otherUser.UserId,
                                    otherUser.UserUsername,
                                    pollingSeconds,
                                    currentInput);

                                nextRefreshTime = DateTime.Now.AddSeconds(pollingSeconds);
                            }

                            await Task.Delay(50);
                        }

                        ConsoleUI.WriteSuccess("Left chat.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                }
            }
        }

        private async Task DrawPrivatePollingChatAsync(
    int otherUserId,
    string otherUsername,
    int pollingSeconds,
    string currentInput)
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser!.UserUsername} Chat With {otherUsername} (Polling Every {pollingSeconds}s)");

            ConsoleUI.Yellow("  Type your message and press Enter to send.");
            ConsoleUI.Yellow("  Type /r to refresh.");
            ConsoleUI.Yellow("  Type /exit to leave.");
            Console.WriteLine();
            ConsoleUI.DrawLine('─');

            var messages = await _chatService.GetPrivateConversationPagedAsync(
                CurrentSession.LoggedInUser.UserId,
                otherUserId,
                1,
                10);

            if (messages.Count == 0)
            {
                ConsoleUI.WriteInfo("No messages yet.");
            }
            else
            {
                foreach (var message in messages)
                {
                    ConsoleUI.Yellow($"  [{message.PrivateMessageSentAt:HH:mm}]  {message.Sender?.UserUsername}: {message.PrivateMessageText}");
                    Console.WriteLine();
                }
            }

            ConsoleUI.DrawLine('─');
            ConsoleUI.YellowInline("  Message: " + currentInput);
        }

        public async Task ViewMyGroupsAsync()
        {
            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.DrawHeader("Groups");
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string searchText = string.Empty;
                string sortInput = "1";
                bool isRunning = true;

                while (isRunning)
                {
                    ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser.UserUsername}'s Groups");

                    var allGroups = await _chatService.GetMyGroupsAsync(CurrentSession.LoggedInUser.UserId);
                    var groups = allGroups.ToList();
                    int totalGroupsCount = groups.Count;

                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        groups = groups.Where(group =>
                            group.ChatGroupName.ToLower().Contains(searchText.ToLower()) ||
                            (group.Project != null && group.Project.ProjectName.ToLower().Contains(searchText.ToLower()))).ToList();
                    }

                    string sortName = "Group name A-Z";

                    switch (sortInput)
                    {
                        case "2":
                            {
                                groups = groups.OrderBy(group => group.Project?.ProjectName).ThenBy(group => group.ChatGroupName).ToList();
                                sortName = "Project name A-Z";
                                break;
                            }
                        default:
                            {
                                groups = groups.OrderBy(group => group.ChatGroupName).ToList();
                                sortName = "Group name A-Z";
                                break;
                            }
                    }

                    if (allGroups.Count == 0)
                    {
                        ConsoleUI.WriteInfo("You are not in any groups.");
                    }
                    else if (groups.Count == 0)
                    {
                        ConsoleUI.DrawResultSummary(totalGroupsCount, groups.Count, searchText);
                        ConsoleUI.WriteInfo("No groups found by this search.");
                    }
                    else
                    {
                        ConsoleUI.DrawResultSummary(totalGroupsCount, groups.Count, searchText);

                        foreach (var group in groups)
                        {
                            string projectName = group.Project?.ProjectName ?? "-";
                            ConsoleUI.Yellow($"  [{group.ChatGroupId}]  {group.ChatGroupName}  (Project: {projectName})");
                        }
                    }

                    ConsoleUI.DrawListActionMenu(searchText, sortName);
                    string choice = ConsoleUI.Choice();

                    switch (choice)
                    {
                        case "1":
                            {
                                searchText = ConsoleUI.Prompt("Search by group name or project name");
                                break;
                            }
                        case "2":
                            {
                                ConsoleUI.DrawHeader("Sort Groups");
                                ConsoleUI.DrawMenuItem("1", "Group name A-Z");
                                ConsoleUI.DrawMenuItem("2", "Project name A-Z");
                                sortInput = ConsoleUI.Choice();
                                break;
                            }
                        case "3":
                            {
                                searchText = string.Empty;
                                break;
                            }
                        case "4":
                            {
                                sortInput = "1";
                                break;
                            }
                        case "0":
                            {
                                isRunning = false;
                                break;
                            }
                    }
                }
            }
        }

        public async Task SendGroupMessageAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Group Chats");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyGroupsAsync();

                string groupIdInput = ConsoleUI.Prompt("Group ID");

                int groupId = ConsoleUI.ReadInt(groupIdInput);

                if (!ConsoleUI.IsInt(groupIdInput))
                {
                    ConsoleUI.WriteError("Invalid group ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string text = ConsoleUI.Prompt("Message");

                    if (string.IsNullOrWhiteSpace(text))
                    {
                        ConsoleUI.WriteError("Message cannot be empty.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var result = await _chatService.SendGroupMessageAsync(
                            groupId, CurrentSession.LoggedInUser.UserId, text);

                        if (result.IsError)
                        {
                            ConsoleUI.WriteError(result.ErrorMessage);
                        }
                        else
                        {
                            ConsoleUI.WriteSuccess(result.SuccessMessage);
                        }

                        ConsoleUI.PressEnterToContinue();
                    }
                }
            }
        }

        public async Task OpenGroupChatWithPollingAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Group Chats (Polling)");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowMyGroupsAsync();

                string groupIdInput = ConsoleUI.Prompt("Group ID");

                int groupId = ConsoleUI.ReadInt(groupIdInput);

                if (!ConsoleUI.IsInt(groupIdInput))
                {
                    ConsoleUI.WriteError("Invalid group ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var groupResult = await _chatService.GetChatGroupByIdAsync(groupId);

                    if (groupResult.IsError)
                    {
                        ConsoleUI.WriteError(groupResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var group = groupResult.ChatGroup!;

                        int pollingSeconds = await _userService.GetPollingSecondsForUserAsync(
                            CurrentSession.LoggedInUser.UserId);

                        bool chatRunning = true;
                        string currentInput = string.Empty;
                        DateTime nextRefreshTime = DateTime.Now;

                        await DrawGroupPollingChatAsync(
                            groupId,
                            group.ChatGroupName,
                            pollingSeconds,
                            currentInput);

                        while (chatRunning)
                        {
                            if (Console.KeyAvailable)
                            {
                                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                                if (keyInfo.Key == ConsoleKey.Enter)
                                {
                                    string messageText = currentInput.Trim();

                                    if (messageText.ToLower() == "/exit")
                                    {
                                        chatRunning = false;
                                    }
                                    else if (messageText.ToLower() == "/r")
                                    {
                                        currentInput = string.Empty;

                                        await DrawGroupPollingChatAsync(
                                            groupId,
                                            group.ChatGroupName,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                    else if (!string.IsNullOrWhiteSpace(messageText))
                                    {
                                        await _chatService.SendGroupMessageAsync(
                                            groupId,
                                            CurrentSession.LoggedInUser.UserId,
                                            messageText);

                                        currentInput = string.Empty;

                                        await DrawGroupPollingChatAsync(
                                            groupId,
                                            group.ChatGroupName,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                    else
                                    {
                                        currentInput = string.Empty;

                                        await DrawGroupPollingChatAsync(
                                            groupId,
                                            group.ChatGroupName,
                                            pollingSeconds,
                                            currentInput);
                                    }
                                }
                                else if (keyInfo.Key == ConsoleKey.Backspace)
                                {
                                    if (currentInput.Length > 0)
                                    {
                                        currentInput = currentInput.Substring(0, currentInput.Length - 1);

                                        Console.Write("\b \b");
                                    }
                                }
                                else if (!char.IsControl(keyInfo.KeyChar))
                                {
                                    currentInput += keyInfo.KeyChar;
                                    Console.Write(keyInfo.KeyChar);
                                }
                            }

                            if (DateTime.Now >= nextRefreshTime)
                            {
                                await DrawGroupPollingChatAsync(
                                    groupId,
                                    group.ChatGroupName,
                                    pollingSeconds,
                                    currentInput);

                                nextRefreshTime = DateTime.Now.AddSeconds(pollingSeconds);
                            }

                            await Task.Delay(50);
                        }

                        ConsoleUI.WriteSuccess("Left group chat.");
                        ConsoleUI.PressEnterToGoBack();
                    }
                }
            }
        }

        private async Task DrawGroupPollingChatAsync(
    int groupId,
    string groupName,
    int pollingSeconds,
    string currentInput)
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser!.UserUsername}'s Group: {groupName} (Polling Every {pollingSeconds}s)");

            ConsoleUI.Yellow("  Type your message and press Enter to send.");
            ConsoleUI.Yellow("  Type /r to refresh.");
            ConsoleUI.Yellow("  Type /exit to leave.");
            Console.WriteLine();
            ConsoleUI.DrawLine('─');

            var messages = await _chatService.GetGroupMessagesPagedAsync(
                groupId,
                1,
                10);

            if (messages.Count == 0)
            {
                ConsoleUI.WriteInfo("No messages yet.");
            }
            else
            {
                foreach (var message in messages)
                {
                    ConsoleUI.Yellow($"  [{message.GroupMessageSentAt:HH:mm}]  {message.Sender?.UserUsername}: {message.GroupMessageText}");
                    Console.WriteLine();
                }
            }

            ConsoleUI.DrawLine('─');
            ConsoleUI.YellowInline("  Message: " + currentInput);
        }





        public async Task ViewUnreadMessagesAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Unread Messages");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var messages = await _chatService.GetUnreadPrivateMessagesAsync(
                    CurrentSession.LoggedInUser.UserId);

                if (messages.Count == 0)
                {
                    ConsoleUI.WriteInfo("No unread messages.");
                }
                else
                {
                    ConsoleUI.Yellow($"  You have {messages.Count} unread message(s):");
                    Console.WriteLine();

                    foreach (var msg in messages)
                    {
                        ConsoleUI.Yellow($"  [{msg.PrivateMessageSentAt:yyyy-MM-dd HH:mm}]  From {msg.Sender?.UserUsername}: {msg.PrivateMessageText}");
                    }
                }

                ConsoleUI.PressEnterToGoBack();
            }
        }

        public async Task MarkMessagesAsReadAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Messages");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                await ShowConversationPartnersAsync();

                string username = ConsoleUI.Prompt("Mark messages from (username) as read");

                if (string.IsNullOrWhiteSpace(username))
                {
                    ConsoleUI.WriteError("Username cannot be empty.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    var userResult = await _chatService.GetUserByUsernameAsync(username);

                    if (userResult.IsError)
                    {
                        ConsoleUI.WriteError(userResult.ErrorMessage);
                        ConsoleUI.PressEnterToGoBack();
                    }
                    else
                    {
                        var result = await _chatService.MarkMessagesAsReadAsync(
                            userResult.User!.UserId, CurrentSession.LoggedInUser.UserId);

                        if (result.IsError)
                        {
                            ConsoleUI.WriteError(result.ErrorMessage);
                        }
                        else
                        {
                            ConsoleUI.WriteSuccess(result.SuccessMessage);
                        }

                        ConsoleUI.PressEnterToContinue();
                    }
                }
            }
        }
    }
}
