using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Employees.UserSummaries;

public class GetUserSummariesQuery : IQuery<List<UserSummaryModel>>
{
    public List<Guid> UserIds { get; }

    private GetUserSummariesQuery(List<Guid> userIds)
    {
        UserIds = userIds;
    }

    public static GetUserSummariesQuery Create(List<Guid>? userIds) =>
        new(userIds ?? new List<Guid>());
}
