namespace Team5_TaskCollaborationApp_Backnend.Model
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Username { get; set; } = default!;

        // Testing only (prof pattern). Later we can replace with hashing.
        public string Password { get; set; } = default!;

        // "Admin" or "User"
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation (optional but helpful)
        public List<TaskItem> CreatedTasks { get; set; } = new();
        public List<TaskItem> AssignedTasks { get; set; } = new();
    }
}
