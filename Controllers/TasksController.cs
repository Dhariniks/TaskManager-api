using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManager.API.Data;
using TaskManager.API.Models;
 
namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) { _db = db; }
 
        // Gets the logged-in user ID from the JWT token
        private int GetUserId() => int.Parse(User.FindFirstValue("userId")!);
 
        // GET api/tasks?status=Todo&priority=High&projectId=1
        [HttpGet]
        public async Task<ActionResult> GetTasks(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] int? projectId)
        {
            var q = _db.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .Include(t => t.Comments)
                .AsQueryable();
 
            if (!string.IsNullOrEmpty(status))   q = q.Where(t => t.Status   == status);
            if (!string.IsNullOrEmpty(priority)) q = q.Where(t => t.Priority == priority);
            if (projectId.HasValue)              q = q.Where(t => t.ProjectId == projectId.Value);
 
            var list = await q.OrderByDescending(t => t.CreatedAt)
                .Select(t => new TaskDto
                {
                    Id            = t.Id,
                    Title         = t.Title,
                    Description   = t.Description,
                    Status        = t.Status,
                    Priority      = t.Priority,
                    ProjectId     = t.ProjectId,
                    ProjectName   = t.Project != null ? t.Project.Name : null,
                    AssignedToId  = t.AssignedToId,
                    AssignedToName= t.AssignedTo != null ? t.AssignedTo.FullName : null,
                    CreatedByName = t.CreatedBy  != null ? t.CreatedBy.FullName  : null,
                    DueDate       = t.DueDate,
                    CreatedAt     = t.CreatedAt,
                    CommentCount  = t.Comments.Count
                }).ToListAsync();
            return Ok(list);
        }
        [HttpGet("dashboard")]
        public async Task<ActionResult> GetDashboard()
        {
            var userId = GetUserId();
            Console.WriteLine($"Dashboard called for userId: {userId}");
            var all = await _db.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .ToListAsync();
 
            return Ok(new DashboardDto
            {
                TotalTasks      = all.Count,
                TodoTasks       = all.Count(t => t.Status == "Todo"),
                InProgressTasks = all.Count(t => t.Status == "InProgress"),
                DoneTasks       = all.Count(t => t.Status == "Done"),
                TotalProjects   = await _db.Projects.CountAsync(),
                OverdueTasks    = all.Count(t =>
                    t.DueDate.HasValue && t.DueDate < DateTime.Today && t.Status != "Done"),
                MyRecentTasks   = all
                    .Where(t => t.AssignedToId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(5)
                    .Select(t => new TaskDto
                    {
                        Id = t.Id, Title = t.Title, Status = t.Status,
                        Priority = t.Priority, ProjectName = t.Project?.Name,
                        DueDate = t.DueDate
                    }).ToList()
            });
        }
        // GET api/tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetTask(int id)
        {
            var t = await _db.Tasks
                .Include(t => t.Project).Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy).Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (t == null) return NotFound();
            return Ok(new TaskDto
            {
                Id = t.Id, Title = t.Title, Status = t.Status, Priority = t.Priority,
                ProjectId = t.ProjectId, ProjectName = t.Project?.Name,
                AssignedToName = t.AssignedTo?.FullName, DueDate = t.DueDate,
                CommentCount = t.Comments.Count
            });
        }
 
        // POST api/tasks
        [HttpPost]
        public async Task<ActionResult> CreateTask(CreateTaskDto dto)
        {
            var task = new TaskItem
{
    Title        = dto.Title,
    Description  = dto.Description,
    Status       = dto.Status,
    Priority     = dto.Priority,
    ProjectId    = dto.ProjectId,
    AssignedToId = dto.AssignedToId ?? GetUserId(), // ← auto-assign to logged in user
    CreatedById  = GetUserId(),
    DueDate      = dto.DueDate
};
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return Ok(new { task.Id, task.Title });
        }
 
        // PUT api/tasks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, CreateTaskDto dto)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            task.Title       = dto.Title;
            task.Description = dto.Description;
            task.Status      = dto.Status;
            task.Priority    = dto.Priority;
            task.AssignedToId= dto.AssignedToId;
            task.DueDate     = dto.DueDate;
            task.UpdatedAt   = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }
 
        // DELETE api/tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            return NoContent();
        }
 
        // PATCH api/tasks/5/status — quick status update
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            task.Status    = status;
            task.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }
 
        // GET api/tasks/5/comments
        [HttpGet("{id}/comments")]
        public async Task<ActionResult> GetComments(int id)
        {
            var list = await _db.Comments
                .Include(c => c.User)
                .Where(c => c.TaskId == id)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentDto
                {
                    Id        = c.Id,
                    Content   = c.Content,
                    UserName  = c.User!.FullName,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();
            return Ok(list);
        }
 
        // POST api/tasks/5/comments
        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(int id, [FromBody] string content)
        {
            _db.Comments.Add(new Comment { TaskId = id, UserId = GetUserId(), Content = content });
            await _db.SaveChangesAsync();
            return Ok();
        }
 
        // GET api/tasks/dashboard — numbers for the dashboard page
        
    }
}