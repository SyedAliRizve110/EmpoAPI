using System;
using System.Collections.Generic;
using System.Text;

namespace Empo.EmployeeService.Application.Notification.Models
{
    public class SmsMessageModel
    {
        public string Text { get; set; } = string.Empty;
        public string RecipientPhoneNumber { get; set; } = string.Empty;
    }
}
