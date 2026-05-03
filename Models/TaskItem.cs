namespace TaskManager.API.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Todo";
        public string Priority { get; set; } = "Medium";
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
        public int CreatedById { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Project? Project { get; set; }
        public User? AssignedTo { get; set; }
        public User? CreatedBy { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}