using DoTo.Communication.Requests;
using DoTo.Communication.Responses;

namespace DoTo.Application.UseCases.Tasks;

public class CreateTaskUseCase
{
    public ResponseCreateTaskJson Execute(RequestTaskJson request)
    { 
        return new ResponseCreateTaskJson
        {
            Id = 1, 
            Name = request.Name
        };
    }
}
