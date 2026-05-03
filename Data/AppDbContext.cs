using Microsoft.EntityFrameworkCore;
using TaskManager.API.Models;
 
namespace TaskManager.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
 
        // Each DbSet = one table in your database
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Comment> Comments { get; set; }
 
        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Prevent duplicate members in a project
            mb.Entity<ProjectMember>()
              .HasIndex(p => new { p.ProjectId, p.UserId }).IsUnique();
 
            // When AssignedTo user is deleted, set AssignedToId to null
            mb.Entity<TaskItem>()
              .HasOne(t => t.AssignedTo).WithMany(u => u.AssignedTasks)
              .HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.SetNull);
 
            // CreatedBy user cannot be deleted
            mb.Entity<TaskItem>()
              .HasOne(t => t.CreatedBy).WithMany()
              .HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
        }
    }
}