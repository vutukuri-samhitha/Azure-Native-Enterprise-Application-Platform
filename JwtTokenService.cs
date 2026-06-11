namespace CloudScale.Services;

public interface IJwtTokenService
{
    string GenerateToken(string email);
}

public class JwtTokenService : IJwtTokenService
{
    public string GenerateToken(string email)
    {
        return Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(email + DateTime.UtcNow));
    }
}