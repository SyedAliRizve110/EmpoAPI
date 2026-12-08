using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Notification
{
    public class SendNotificationCommand : CommandBase<bool>
    {
        public SendNotificationRequest Request { get; set; }
        public SendNotificationCommand(SendNotificationRequest request)
        {
            Request = request;
        }

        public static SendNotificationCommand Create(SendNotificationRequest request) => new(request);
    }
}
