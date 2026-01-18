namespace TechSolutions.Infrastructure.Identity;

public interface ITokenService
{
    Task<TokenResult> GenerateTokenAsync(ApplicationUser user);
    Task<TokenResult?> RefreshTokenAsync(string refreshToken);
}

public class TokenResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

