namespace BookLibrary.Infrastructure;

public class Encryption
{
    public static string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentNullException("Passwoed is required");
        }
        var result= BCrypt.Net.BCrypt.HashPassword(password);
        return result;
    }
    public static bool Verify(string password, string hash)
    {
        if (string.IsNullOrEmpty(password)) {
            throw new ArgumentNullException($"{nameof(password)} is required");
        }
        if (string.IsNullOrEmpty(hash))
        {
            throw new ArgumentNullException($"{nameof(hash)} is required");
        }

        var valid= BCrypt.Net.BCrypt.Verify(password, hash);
        return valid;
    }

}
