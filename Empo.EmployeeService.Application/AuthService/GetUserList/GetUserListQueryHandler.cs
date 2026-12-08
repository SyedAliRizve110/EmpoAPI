using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.AuthService.Intrfaces;

namespace Empo.EmployeeService.Application.AuthService.GetUserList;

public class GetUserListQueryHandler : IQueryHandler<GetUserListQuery, UserListResponse>
{
    private readonly IUserService _userService;

    public GetUserListQueryHandler(IUserService userService)
    {
        _userService = userService;
    }

    public Task<UserListResponse> Handle(GetUserListQuery query, CancellationToken cancellationToken)
    {
        return _userService.ListUsersAsync(query.Request);
    }
}
