using DoTo.Communication.Enum;

namespace DoTo.Communication.Responses;

public class ResponseTaskJson
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime Duedate { get; set; }
    public Enum.TaskStatus Status { get; set; }
}
