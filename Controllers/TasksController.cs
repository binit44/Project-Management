using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Models;
using System.Security.Claims;

namespace ProjectManagementAPI.Controllers
{
    [ApiController]
    [Route("api/projects/{projectId}/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetTasks(Guid projectId)
        {
            var tasks = _context.Tasks.Where(t => t.ProjectId == projectId).ToList();
            return Ok(tasks);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager,Developer")]
        public IActionResult CreateTask(Guid projectId, ProjectTask task)
        {
            var project = _context.Projects.Find(projectId);
            if (project == null) return NotFound("Project not found");

            if (User.IsInRole("Developer"))
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (!project.DeveloperIds.Contains(userId))
                    return Forbid();
            }

            task.Id = Guid.NewGuid();
            task.ProjectId = projectId;
            task.CreatedAt = DateTime.UtcNow;
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return Ok(task);
        }

        [HttpPut("/api/tasks/{taskId}")]
        [Authorize(Roles = "Admin,ProjectManager,Developer")]
        public IActionResult UpdateTask(Guid taskId, ProjectTask updatedTask)
        {
            var task = _context.Tasks.Find(taskId);
            if (task == null) return NotFound();

            var project = _context.Projects.Find(task.ProjectId);
            if (project == null) return NotFound("Project not found");

            if (User.IsInRole("Developer"))
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (!project.DeveloperIds.Contains(userId))
                    return Forbid();
            }

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.DueDate = updatedTask.DueDate;
            _context.SaveChanges();
            return Ok(task);
        }

        [HttpDelete("/api/tasks/{taskId}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public IActionResult DeleteTask(Guid taskId)
        {
            var task = _context.Tasks.Find(taskId);
            if (task == null) return NotFound();
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
