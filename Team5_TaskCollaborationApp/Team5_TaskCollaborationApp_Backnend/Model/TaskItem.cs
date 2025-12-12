namespace Team5_TaskCollaborationApp_Backnend.Model
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = default!;
        public string? Description { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.ToDo;

        public int CreatedById { get; set; }
        public int? AssignedToId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsArchived { get; set; } = false;
        public DateTime? ArchivedAt { get; set; }

        // Navigation
        public User? CreatedBy { get; set; }
        public User? AssignedTo { get; set; }
    }
}
