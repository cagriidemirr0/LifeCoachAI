using System.Security.Cryptography;
using System.Text;

namespace LifeCoachAI.Services;

public static class ApiKeyStore
{
    private static readonly string folder = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "LifeCoachAI");

    private static readonly string file =
        Path.Combine(folder, "groq.key");

    public static void Save(string key)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("API anahtarı koruması Windows gerektirir.");

        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("API anahtari bos olamaz.");

        Directory.CreateDirectory(folder);

        var encrypted = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(key.Trim()),
            null,
            DataProtectionScope.CurrentUser);

        File.WriteAllBytes(file, encrypted);
    }

    public static string? Load()
    {
        if (!OperatingSystem.IsWindows() || !File.Exists(file))
            return null;

        try
        {
            var encrypted = File.ReadAllBytes(file);

            var decrypted = ProtectedData.Unprotect(
                encrypted,
                null,
                DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(decrypted);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public static void Delete()
    {
        if (File.Exists(file))
            File.Delete(file);
    }
}
