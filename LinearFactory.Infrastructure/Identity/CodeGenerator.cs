using System.Security.Cryptography;

namespace LinearFactory.Infrastructure.Identity;

public static class CodeGenerator
{
    public static string Generate6DigitCode()
    {
        var bytes = new byte[4];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        var number = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 900000 + 100000;
        return number.ToString();
    }
}
