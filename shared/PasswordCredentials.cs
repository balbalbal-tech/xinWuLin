using System.Security.Cryptography;
namespace Jianxia2.Shared;

// Existing local-server algorithm, shared by explicit runtime profiles.
public static class PasswordCredentials
{
    public const int Iterations=210000;
    public static (string Salt,string Hash) Create(string password)
    {byte[] salt=RandomNumberGenerator.GetBytes(16);return(Convert.ToBase64String(salt),Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,32)));}
    public static bool Verify(string password,string salt,string hash,int iterations)
    {byte[] expected=Convert.FromBase64String(hash),actual=Rfc2898DeriveBytes.Pbkdf2(password,Convert.FromBase64String(salt),iterations,HashAlgorithmName.SHA256,32);return CryptographicOperations.FixedTimeEquals(expected,actual);}
}
