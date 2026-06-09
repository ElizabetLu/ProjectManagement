using Microsoft.EntityFrameworkCore;
using ProjectManagement.BusinessLogics.Base;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Dictionaries;

namespace ProjectManagement.Services
{
    public class ProjectNoteService
    {
        public class ActionResult : BusinessLogicResultBase
        {
            public string SuccessMessage { get; set; } = string.Empty;
        }

        public async Task<List<ProjectNote>> GetProjectNotesAsync(int projectId)
        {
            using (var dbContext = new AppDbContext())
            {
                return await dbContext.ProjectNotes
                    .Include(n => n.CreatedByUser)
                    .Where(n => n.ProjectId == projectId && n.IsDeleted == false)
                    .OrderByDescending(n => n.CreatedAt) // show the new ones first
                    .ToListAsync();
            }
        }

        public async Task<ActionResult> CreateNoteAsync(
            int projectId, int userId, string title, string content)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();

                Project? project = await dbContext.Projects
                    .FirstOrDefaultAsync(p => p.ProjectId == projectId && p.ProjectIsDeleted == false);

                if (project == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Project not found.";
                }
                else if (project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Notes can be created only in active projects.";
                }
                else
                {
                    ProjectNote note = new ProjectNote
                    {
                        ProjectId = projectId,
                        CreatedByUserId = userId,
                        ProjectNoteTitle = title,
                        ProjectNoteContent = content,
                        CreatedAt = DateTime.Now,
                        IsDeleted = false
                    };

                    ActivityLog log = new ActivityLog
                    {
                        UserId = userId,
                        ActivityLogType = ActivityType.CreateProject,
                        ActivityLogDescription = "Added note to project " + projectId,
                        ActivityLogCreatedAt = DateTime.Now
                    };

                    await dbContext.ProjectNotes.AddAsync(note);
                    await dbContext.ActivityLogs.AddAsync(log);
                    await dbContext.SaveChangesAsync();

                    result.SuccessMessage = "Note created.";
                }

                return result;
            }
        }

        public async Task<ActionResult> UpdateNoteAsync(int noteId, string title, string content)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectNote? note = await dbContext.ProjectNotes
                    .Include(n => n.Project)
                    .FirstOrDefaultAsync(n => n.ProjectNoteId == noteId && n.IsDeleted == false);

                if (note == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Note not found.";
                }
                else if (note.Project == null || note.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Notes can be updated only in active projects.";
                }
                else
                {
                    note.ProjectNoteTitle = title;
                    note.ProjectNoteContent = content;
                    note.UpdatedAt = DateTime.Now;

                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Note updated.";
                }

                return result;
            }
        }

        public async Task<ActionResult> DeleteNoteAsync(int noteId)
        {
            using (var dbContext = new AppDbContext())
            {
                ActionResult result = new ActionResult();
                ProjectNote? note = await dbContext.ProjectNotes
                    .Include(n => n.Project)
                    .FirstOrDefaultAsync(n => n.ProjectNoteId == noteId);

                if (note == null)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Note not found.";
                }
                else if (note.Project == null || note.Project.ProjectStatus != ProjectStatus.Active)
                {
                    result.IsError = true;
                    result.ErrorMessage = "Notes can be deleted only in active projects.";
                }
                else
                {
                    note.IsDeleted = true;
                    await dbContext.SaveChangesAsync();
                    result.SuccessMessage = "Note deleted.";
                }

                return result;
            }
        }
    }
}
