namespace WebAppApi.Application.DTOs.Auth;

public sealed class UserLoginDto
{
    public string? Email { get; set; }

    public string? Password { get; set; }
}
