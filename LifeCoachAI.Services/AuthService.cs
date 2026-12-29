using System.Security.Cryptography;
using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public class AuthService : IAuthService
{
    public User Register(string name, string email, string password)
    {
        name = name.Trim();
        email = email.Trim().ToLowerInvariant();

        if (name.Length < 2)
            throw new Exception("Ad soyad gecersiz.");

        if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
            throw new Exception("E-posta gecersiz.");

        if (password.Length < 8)
            throw new Exception("Sifre en az 8 karakter olmalidir.");

        using var db = new AppDbContext();

        if (db.Users.Any(x => x.Email == email))
            throw new Exception("Bu e-posta zaten kayitli.");

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 600000,
            HashAlgorithmName.SHA256, 32);

        var user = new User
        {
            FullName = name,
            Email = email,
            PasswordHash = Convert.ToBase64String(salt)
                + ":" + Convert.ToBase64String(hash)
        };

        db.Users.Add(user);
        db.SaveChanges();

        return user;
    }

    public User? Login(string email, string password)
    {
        using var db = new AppDbContext();

        email = email.Trim().ToLowerInvariant();

        var user = db.Users.FirstOrDefault(x => x.Email == email);

        if (user == null)
            return null;

        var parts = user.PasswordHash.Split(':');

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);

        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 600000,
            HashAlgorithmName.SHA256, 32);

        return CryptographicOperations.FixedTimeEquals(
            actual, expected) ? user : null;
    }
}
