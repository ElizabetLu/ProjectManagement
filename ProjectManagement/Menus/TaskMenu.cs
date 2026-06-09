using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.BusinessLogics.Tasks;
using ProjectManagement.UI;

namespace ProjectManagement.Menus
{
    public class TaskMenu
    {
        private readonly TaskPanel _taskPanel;

        public TaskMenu(TaskPanel taskPanel)
        {
            _taskPanel = taskPanel;
        }

        public async Task ShowAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks");

                ConsoleUI.DrawMenuItem("1", "View Tasks");
                ConsoleUI.DrawMenuItem("2", "Create Task");
                ConsoleUI.DrawMenuItem("3", "Edit Task");
                ConsoleUI.DrawMenuItem("4", "Delete Task");
                ConsoleUI.DrawMenuItem("5", "Update Task Status");
                ConsoleUI.DrawMenuItem("6", "Mark All Tasks Done");
                ConsoleUI.DrawMenuItem("7", "Comments");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _taskPanel.ViewProjectTasksAsync();
                            break;
                        }
                    case "2":
                        {
                            await _taskPanel.CreateTaskAsync();
                            break;
                        }
                    case "3":
                        {
                            await _taskPanel.EditTaskAsync();
                            break;
                        }
                    case "4":
                        {
                            await _taskPanel.DeleteTaskAsync();
                            break;
                        }
                    case "5":
                        {
                            await _taskPanel.UpdateTaskStatusAsync();
                            break;
                        }
                    case "6":
                        {
                            await _taskPanel.MarkAllTasksDoneAsync();
                            break;
                        }
                    case "7":
                        {
                            await ShowCommentsMenuAsync();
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

        private async Task ShowCommentsMenuAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Tasks Comments");

                ConsoleUI.DrawMenuItem("1", "View Comments");
                ConsoleUI.DrawMenuItem("2", "Add Comment");
                ConsoleUI.DrawMenuItem("3", "Edit Comment");
                ConsoleUI.DrawMenuItem("4", "Delete Comment");
                ConsoleUI.DrawMenuItemExit();

                string choice = ConsoleUI.Choice();

                switch (choice)
                {
                    case "1":
                        {
                            await _taskPanel.ViewCommentsAsync();
                            break;
                        }
                    case "2":
                        {
                            await _taskPanel.AddCommentAsync();
                            break;
                        }
                    case "3":
                        {
                            await _taskPanel.EditCommentAsync();
                            break;
                        }
                    case "4":
                        {
                            await _taskPanel.DeleteCommentAsync();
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
