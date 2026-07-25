namespace WebAppApi.Application.DTOs.Auth;

public sealed class TokenDto
{
    public string Token { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
