using DoTo.Communication.Enum;

namespace DoTo.Communication.Requests;

public class UpdateTaskJson
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public Enum.TaskStatus Status { get; set; }
    public DateTime Duedate { get; set; }
}
