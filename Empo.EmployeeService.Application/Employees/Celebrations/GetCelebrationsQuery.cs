using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Employees.Celebrations;

public class GetCelebrationsQuery : IQuery<List<CelebrationModel>>
{
    public int Days { get; }

    private GetCelebrationsQuery(int days)
    {
        Days = days;
    }

    public static GetCelebrationsQuery Create(int? days)
    {
        var d = days ?? 30;
        if (d < 1) d = 1;
        if (d > 60) d = 60;
        return new GetCelebrationsQuery(d);
    }
}
