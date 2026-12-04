using System.Text;

namespace Empo.BuildingBlocks.Infrastructure.Configuration.PasswordGenerator;

public static class RandomStringGenerator
{
    public static string RandomString(int size, bool lowerCase)
    {
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < size; i++)
        {
            char ch = (char)System.Security.Cryptography.RandomNumberGenerator.GetInt32(65, 91);
            builder.Append(ch);
        }
        if (lowerCase)
            return builder.ToString().ToLower();
        return builder.ToString();
    }
}
