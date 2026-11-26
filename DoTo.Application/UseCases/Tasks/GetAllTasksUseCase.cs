using DoTo.Communication.Enum;
using DoTo.Communication.Responses;

namespace DoTo.Application.UseCases.Tasks;

public class GetAllTasksUseCase
{
    public ResponseGetAllTasksJson Execute()
    {
        return new ResponseGetAllTasksJson
        {
            Tasks = new List<ResponseShortTaskJson>
            {
                new ResponseShortTaskJson
                {
                    Id = 1,
                    Name = "Task 1",
                    Priority = TaskPriority.Medium,
                    Status = Communication.Enum.TaskStatus.Completed
                },
                new ResponseShortTaskJson
                {
                    Id = 2,
                    Name = "Task 2",
                    Priority = TaskPriority.High,
                    Status = Communication.Enum.TaskStatus.Pending
                }
            }
        };
    }
}
