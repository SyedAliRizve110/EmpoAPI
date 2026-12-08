using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Application.Contracts;
using Empo.MediaService.Application.ProfilePicture.Upload;

namespace Empo.MediaService.Application.ProfilePicture.Get;

public class GetProfilePictureQueryHandler : IQueryHandler<GetProfilePictureQuery, ProfilePictureResponse?>
{
    private readonly IProfilePictureService _service;

    public GetProfilePictureQueryHandler(IProfilePictureService service)
    {
        _service = service;
    }

    public async Task<ProfilePictureResponse?> Handle(GetProfilePictureQuery query, CancellationToken cancellationToken)
    {
        return await _service.GetByEmployeeIdAsync(query.EmployeeId);
    }
}
