using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.AuthService.GetUserList;

public class GetUserListQuery : IQuery<UserListResponse>
{
    public UserListRequest Request { get; }

    private GetUserListQuery(UserListRequest request)
    {
        Request = request;
    }

    public static GetUserListQuery Create(UserListRequest? request) =>
        new(request ?? new UserListRequest());
}
