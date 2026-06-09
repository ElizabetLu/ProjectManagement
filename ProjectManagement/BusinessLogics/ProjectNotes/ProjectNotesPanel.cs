using ProjectManagement.BusinessLogics.Auth;
using ProjectManagement.Services;
using ProjectManagement.UI;

namespace ProjectManagement.BusinessLogics.ProjectNotes
{
    public class ProjectNotePanel
    {
        private readonly ProjectNoteService _projectNoteService;
        private readonly ProjectService _projectService;

        public ProjectNotePanel(ProjectNoteService projectNoteService, ProjectService projectService)
        {
            _projectNoteService = projectNoteService;
            _projectService = projectService;
        }

        public async Task CreateNoteAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Notes");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                int projectId = await ShowProjectsAndGetIdAsync();

                if (projectId == 0)
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string noteTitle = ConsoleUI.Prompt("Title");
                    string noteContent = ConsoleUI.Prompt("Content");

                    var result = await _projectNoteService.CreateNoteAsync(projectId, CurrentSession.LoggedInUser.UserId, noteTitle, noteContent);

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

        public async Task ViewNotesAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Notes");

            if (CurrentSession.LoggedInUser == null)
            {
                ConsoleUI.WriteError("You are not logged in.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                int projectId = await ShowProjectsAndGetIdAsync();

                if (projectId == 0)
                {
                    ConsoleUI.WriteError("Invalid project ID.");
                    ConsoleUI.PressEnterToGoBack();
                }
                else
                {
                    string searchText = string.Empty;
                    string sortInput = "1";
                    bool isRunning = true;

                    while (isRunning)
                    {
                        ConsoleUI.DrawHeader("Project Notes");

                        var allProjectNotes = await _projectNoteService.GetProjectNotesAsync(projectId);
                        var projectNotes = allProjectNotes.ToList();
                        int totalNotesCount = projectNotes.Count;

                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            projectNotes = projectNotes.Where(projectNote =>
                                projectNote.ProjectNoteTitle.ToLower().Contains(searchText.ToLower()) ||
                                projectNote.ProjectNoteContent.ToLower().Contains(searchText.ToLower()) ||
                                (projectNote.CreatedByUser != null && projectNote.CreatedByUser.UserUsername.ToLower().Contains(searchText.ToLower()))).ToList();
                        }

                        string sortName = "Newest first";

                        switch (sortInput)
                        {
                            case "2":
                                {
                                    projectNotes = projectNotes.OrderBy(projectNote => projectNote.CreatedAt).ToList();
                                    sortName = "Oldest first";
                                    break;
                                }
                            case "3":
                                {
                                    projectNotes = projectNotes.OrderBy(projectNote => projectNote.ProjectNoteTitle).ToList();
                                    sortName = "Title A-Z";
                                    break;
                                }
                            case "4":
                                {
                                    projectNotes = projectNotes.OrderBy(projectNote => projectNote.CreatedByUser?.UserUsername).ToList();
                                    sortName = "Creator A-Z";
                                    break;
                                }
                            default:
                                {
                                    projectNotes = projectNotes.OrderByDescending(projectNote => projectNote.CreatedAt).ToList();
                                    sortName = "Newest first";
                                    break;
                                }
                        }

                        if (allProjectNotes.Count == 0)
                        {
                            ConsoleUI.WriteInfo("No notes found.");
                        }
                        else if (projectNotes.Count == 0)
                        {
                            ConsoleUI.DrawResultSummary(totalNotesCount, projectNotes.Count, searchText);
                            ConsoleUI.WriteInfo("No notes found by this search.");
                        }
                        else
                        {
                            ConsoleUI.DrawResultSummary(totalNotesCount, projectNotes.Count, searchText);

                            foreach (var projectNote in projectNotes)
                            {
                                ConsoleUI.Yellow($"  [{projectNote.ProjectNoteId}]  {projectNote.ProjectNoteTitle}  by {projectNote.CreatedByUser?.UserUsername}  ({projectNote.CreatedAt:yyyy-MM-dd})");
                                ConsoleUI.Yellow($"  {projectNote.ProjectNoteContent}");
                                Console.WriteLine();
                            }
                        }

                        ConsoleUI.DrawListActionMenu(searchText, sortName);
                        string choice = ConsoleUI.Choice();

                        switch (choice)
                        {
                            case "1":
                                {
                                    searchText = ConsoleUI.Prompt("Search by note title, content or creator");
                                    break;
                                }
                            case "2":
                                {
                                    ConsoleUI.DrawHeader("Sort Notes");
                                    ConsoleUI.DrawMenuItem("1", "Newest first");
                                    ConsoleUI.DrawMenuItem("2", "Oldest first");
                                    ConsoleUI.DrawMenuItem("3", "Title A-Z");
                                    ConsoleUI.DrawMenuItem("4", "Creator A-Z");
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
        }

        public async Task EditNoteAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Notes");

            string noteIdInput = ConsoleUI.Prompt("Note ID");
            int noteId = ConsoleUI.ReadInt(noteIdInput);

            if (!ConsoleUI.IsInt(noteIdInput))
            {
                ConsoleUI.WriteError("Invalid note ID.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                string noteTitle = ConsoleUI.Prompt("New Title");
                string noteContent = ConsoleUI.Prompt("New Content");

                var result = await _projectNoteService.UpdateNoteAsync(noteId, noteTitle, noteContent);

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

        public async Task DeleteNoteAsync()
        {
            ConsoleUI.DrawHeader($"{CurrentSession.LoggedInUser?.UserUsername}'s Notes");

            string noteIdInput = ConsoleUI.Prompt("Note ID");
            int noteId = ConsoleUI.ReadInt(noteIdInput);

            if (!ConsoleUI.IsInt(noteIdInput))
            {
                ConsoleUI.WriteError("Invalid note ID.");
                ConsoleUI.PressEnterToGoBack();
            }
            else
            {
                var result = await _projectNoteService.DeleteNoteAsync(noteId);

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

        private async Task<int> ShowProjectsAndGetIdAsync()
        {
            int projectId = 0;

            if (CurrentSession.LoggedInUser != null)
            {
                var projects = await _projectService.GetMyProjectsPagedAsync(CurrentSession.LoggedInUser.UserId, 1, 100);

                ConsoleUI.Yellow("  Your Projects:");
                Console.WriteLine();

                foreach (var project in projects)
                {
                    ConsoleUI.Yellow($"  [{project.ProjectId}]  {project.ProjectName}");
                }

                Console.WriteLine();

                string projectIdInput = ConsoleUI.Prompt("Project ID");
                projectId = ConsoleUI.ReadInt(projectIdInput);

                if (!ConsoleUI.IsInt(projectIdInput))
                {
                    projectId = 0;
                }
            }

            return projectId;
        }
    }
}
