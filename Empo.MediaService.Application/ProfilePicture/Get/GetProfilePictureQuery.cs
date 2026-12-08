using Empo.BuildingBlocks.Application.Contracts;
using Empo.MediaService.Application.ProfilePicture.Upload;

namespace Empo.MediaService.Application.ProfilePicture.Get;

public class GetProfilePictureQuery : IQuery<ProfilePictureResponse?>
{
    public Guid EmployeeId { get; set; }

    public static GetProfilePictureQuery Create(Guid employeeId)
    {
        return new GetProfilePictureQuery
        {
            EmployeeId = employeeId
        };
    }
}
