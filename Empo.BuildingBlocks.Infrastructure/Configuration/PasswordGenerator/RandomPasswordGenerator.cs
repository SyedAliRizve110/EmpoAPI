using System.Text;

namespace Empo.BuildingBlocks.Infrastructure.Configuration.PasswordGenerator;

public static class RandomPasswordGenerator
{
    public static Task<string> RandomPassword(int size = 0)
    {
        string _char = "!@#$%&*";
        int num = System.Security.Cryptography.RandomNumberGenerator.GetInt32(0, _char.Length);
        var specialChar = _char[num];
        StringBuilder builder = new StringBuilder();
        builder.Append(RandomStringGenerator.RandomString(4, true));
        builder.Append(RandomNumberGenerator.RandomNumber(1000, 10000));
        builder.Append(RandomStringGenerator.RandomString(2, false));
        var password = builder.ToString();
        return Task.FromResult(password + specialChar);
    }
}
