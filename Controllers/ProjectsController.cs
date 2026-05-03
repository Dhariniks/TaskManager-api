using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManager.API.Data;
using TaskManager.API.Models;
 
namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/projects")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db) { _db = db; }
        private int GetUserId() => int.Parse(User.FindFirstValue("userId")!);
 
        // GET api/projects
        [HttpGet]
        public async Task<ActionResult> GetProjects()
        {
            var list = await _db.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .Include(p => p.Members)
                .Select(p => new ProjectDto
                {
                    Id          = p.Id,
                    Name        = p.Name,
                    Description = p.Description,
                    Status      = p.Status,
                    OwnerName   = p.Owner!.FullName,
                    TaskCount   = p.Tasks.Count,
                    MemberCount = p.Members.Count,
                    CreatedAt   = p.CreatedAt
                }).ToListAsync();
            return Ok(list);
        }
 
        // POST api/projects
        [HttpPost]
        public async Task<ActionResult> CreateProject(CreateProjectDto dto)
        {
            var userId = GetUserId();
            var project = new Project
            {
                Name        = dto.Name,
                Description = dto.Description,
                OwnerId     = userId
            };
            _db.Projects.Add(project);
            await _db.SaveChangesAsync();
 
            // Automatically add creator as a member
            _db.ProjectMembers.Add(new ProjectMember { ProjectId = project.Id, UserId = userId });
            await _db.SaveChangesAsync();
 
            return Ok(new ProjectDto { Id = project.Id, Name = project.Name });
        }
 
        // DELETE api/projects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _db.Projects.FindAsync(id);
            if (project == null) return NotFound();
            _db.Projects.Remove(project);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}