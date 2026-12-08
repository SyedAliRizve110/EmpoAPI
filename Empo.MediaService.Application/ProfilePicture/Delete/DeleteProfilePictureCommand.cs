using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.MediaService.Application.ProfilePicture.Delete;

public class DeleteProfilePictureCommand : CommandBase<bool>
{
    public Guid EmployeeId { get; set; }

    public static DeleteProfilePictureCommand Create(Guid employeeId)
    {
        return new DeleteProfilePictureCommand
        {
            EmployeeId = employeeId
        };
    }
}
