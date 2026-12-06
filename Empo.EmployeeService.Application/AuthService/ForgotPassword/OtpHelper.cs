using System.Security.Cryptography;
using System.Text;

namespace Empo.EmployeeService.Application.AuthService.ForgotPassword;

internal static class OtpHelper
{
    public static string HashOtp(string otp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp.Trim())));
}
