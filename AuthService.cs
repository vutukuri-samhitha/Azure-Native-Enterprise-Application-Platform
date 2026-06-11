namespace CloudScale.Services;

public interface IAuthService
{
    string Login(string email, string password);
}

public class AuthService : IAuthService
{
    private readonly IJwtTokenService _jwt;

    public AuthService(IJwtTokenService jwt)
    {
        _jwt = jwt;
    }

    public string Login(string email, string password)
    {
        return _jwt.GenerateToken(email);
    }
}