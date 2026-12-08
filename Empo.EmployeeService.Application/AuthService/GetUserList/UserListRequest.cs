using Empo.BuildingBlocks.Application.SharedModels;

namespace Empo.EmployeeService.Application.AuthService.GetUserList;

public class UserListRequest : ModelFilterBase
{
    public string? Search { get; set; }
    public Guid? RoleId { get; set; }
    public bool? IsActive { get; set; }
}
