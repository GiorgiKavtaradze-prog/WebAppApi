using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebAppApi.Api.Contracts;
using WebAppApi.Application.Abstractions.Services;
using WebAppApi.Application.DTOs.Auth;

namespace WebAppApi.Api.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[EnableRateLimiting("auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(ResponseResult<TokenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseResult<TokenDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseResult<TokenDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(
        [FromBody] UserLoginDto userLoginDto,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(userLoginDto, cancellationToken);
        var message = result.Message;

        if (!result.IsSuccess)
        {
            if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(ResponseResult<TokenDto>.Failure(result.Data, message));
            }

            return BadRequest(ResponseResult<TokenDto>.Failure(result.Data, message));
        }

        return Ok(ResponseResult<TokenDto>.Success(result.Data, message));
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] UserRegisterDto userRegisterDto,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(userRegisterDto, cancellationToken);
        var message = result.Message;

        if (!result.IsSuccess)
        {
            return BadRequest(ResponseResult<string>.Failure(null, message));
        }

        return Created(string.Empty, ResponseResult<string>.Success(null, message));
    }
}