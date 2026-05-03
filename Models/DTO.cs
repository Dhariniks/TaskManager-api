namespace TaskManager.API.Models
{
    // Auth
    public record LoginRequest(string Email, string Password);
    public record RegisterRequest(string FullName, string Email, string Password);
    public record AuthResponse(string Token, string FullName, string Email, string Role, int UserId);
 
    // Tasks
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CommentCount { get; set; }
    }
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Todo";
        public string Priority { get; set; } = "Medium";
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
        public DateTime? DueDate { get; set; }
    }
 
    // Projects
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public int MemberCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class CreateProjectDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
 
    // Dashboard
    public class DashboardDto
    {
        public int TotalTasks { get; set; }
        public int TodoTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int DoneTasks { get; set; }
        public int TotalProjects { get; set; }
        public int OverdueTasks { get; set; }
        public List<TaskDto> MyRecentTasks { get; set; } = new();
    }
 
    // Comments
    public class CommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}