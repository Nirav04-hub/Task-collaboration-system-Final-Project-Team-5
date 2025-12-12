namespace Team5_TaskCollaborationApp_Backnend.Model
{
    public class TaskUpdateRequest
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; }
        public int? AssignedToId { get; set; }
    }
}
