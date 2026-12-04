namespace Empo.BuildingBlocks.Infrastructure.Configuration.PasswordGenerator;

public static class RandomNumberGenerator
{
    public static int RandomNumber(int min, int max)
    {
        return System.Security.Cryptography.RandomNumberGenerator.GetInt32(min, max);
    }
}
