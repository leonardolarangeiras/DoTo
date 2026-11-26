using DoTo.Communication.Responses;

namespace DoTo.Application.UseCases.Tasks;

public class GetTaskUseCase
{
    public ResponseTaskJson Execute(int id)
    {
        return new ResponseTaskJson
        {
            Id = id,
            Name = "Task 1",
            Description = "Description of Task 1",
            Priority = Communication.Enum.TaskPriority.Medium,
            Duedate = DateTime.Now.AddDays(7),
            Status = Communication.Enum.TaskStatus.Pending
        };
    }
}
