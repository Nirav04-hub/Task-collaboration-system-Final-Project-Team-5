namespace Team5_TaskCollaborationApp_Backnend.Model
{
    public class TaskCreateRequest
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.ToDo;
        public int? AssignedToId { get; set; }
    }
}
