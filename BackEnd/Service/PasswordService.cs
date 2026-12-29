public class PassWordService
{
    public string HashPassword(string passWord)
    {
        return BCrypt.Net.BCrypt.HashPassword(passWord);
    }

    public bool VerifyPassword(string passWord, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(passWord, hash);
    }
}