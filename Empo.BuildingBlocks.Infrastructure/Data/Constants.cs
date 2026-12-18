namespace Empo.BuildingBlocks.Infrastructure.Data;

public class Constants
{
    public static readonly Guid DefaultTenantId = new Guid("11111111-1111-1111-1111-111111111111");
    public const string DefaultCompanyName = "JustFlow Workspace";

    public static readonly Guid AdminEmployeeId = new Guid("31f29e8c-1ccb-400b-99f8-9d03194ebc23");
    public static readonly Guid AdminRoleId = new Guid("e4b49093-ab55-47a2-91ef-1681372c7e6c");
    public static readonly Guid EmployeeRoleId = new Guid("364b4583-c5cf-468e-a269-fbef8e683738");
    public static readonly Guid AdminUserId = new Guid("c0138cd8-98c8-44c1-aa79-ac489e57d1b5");

    public static readonly Guid AddEmployeePermissionId = new Guid("e01e7324-2d10-45ed-b8b7-a15ced9320c5");
    public static readonly Guid GetEmployeePermissionId = new Guid("7845a4bc-aebb-4627-b307-558342fab6b5");
    public static readonly Guid UpdateEmployeePermissionId = new Guid("8be3f794-30f4-485d-907a-78f389884cda");
    public static readonly Guid ListEmployeePermissionId = new Guid("f5079067-b225-4a2f-a876-ce01cc41f6cf");
}
