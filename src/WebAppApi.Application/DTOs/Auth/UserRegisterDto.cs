namespace WebAppApi.Application.DTOs.Auth;

public sealed class UserRegisterDto
{
    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }
}
