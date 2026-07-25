using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Domain.Common;

namespace WebAppApi.Application.Abstractions.Services;

public interface IAuthService
{
    Task<Result<TokenDto>> LoginAsync(UserLoginDto dto, CancellationToken cancellationToken = default);

    Task<Result> RegisterAsync(UserRegisterDto dto, CancellationToken cancellationToken = default);
}
