using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Data;
using ProjectManagementAPI.Models;
using System.Security.Claims;

namespace ProjectManagementAPI.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        //[Authorize]
        public IActionResult GetProjects() => Ok(_context.Projects.ToList());

        [HttpGet("{id}")]
       // [Authorize]
        public IActionResult GetProject(Guid id)
        {
            var project = _context.Projects.Find(id);
            return project == null ? NotFound() : Ok(project);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public IActionResult CreateProject(Project project)
        {
            project.Id = Guid.NewGuid();
            project.CreatedAt = DateTime.UtcNow;
            _context.Projects.Add(project);
            _context.SaveChanges();
            return Ok(project);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public IActionResult UpdateProject(Guid id, Project updated)
        {
            var project = _context.Projects.Find(id);
            if (project == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("ProjectManager") && project.ProjectManagerId.ToString() != userId)
                return Forbid();

            project.Name = updated.Name;
            project.Description = updated.Description;
            project.Status = updated.Status;
            _context.SaveChanges();
            return Ok(project);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteProject(Guid id)
        {
            var project = _context.Projects.Find(id);
            if (project == null) return NotFound();
            _context.Projects.Remove(project);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
