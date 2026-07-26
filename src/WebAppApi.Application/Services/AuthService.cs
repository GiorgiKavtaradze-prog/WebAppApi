using AutoMapper;
using Microsoft.Extensions.Logging;
using WebAppApi.Application.Abstractions.Persistence;
using WebAppApi.Application.Abstractions.Security;
using WebAppApi.Application.Abstractions.Services;
using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Domain.Common;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IMapper mapper,
    ILogger<AuthService> logger) : IAuthService
{
    private const string InvalidRequestMessage = "Please provide all required details.";
    private const string RegistrationSuccessMessage = "User registered successfully.";
    private const string LoginSuccessMessage = "Login successful.";

    public async Task<Result<TokenDto>> LoginAsync(UserLoginDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return Result<TokenDto>.Failure(InvalidRequestMessage);
        }

        var normalizedEmail = NormalizeEmail(dto.Email);
        var existingUser = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (existingUser is null)
        {
            logger.LogWarning("Login attempt for non-existent user: {Email}", normalizedEmail);
            return Result<TokenDto>.Failure("User not found. Please check your credentials.");
        }

        if (!passwordHasher.Verify(dto.Password, existingUser.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for user: {Email}", normalizedEmail);
            return Result<TokenDto>.Failure("Invalid password.");
        }

        var token = jwtTokenGenerator.GenerateToken(existingUser);
        var tokenDto = new TokenDto
        {
            Token = token,
            Message = LoginSuccessMessage
        };

        logger.LogInformation("User logged in successfully: {Email}", normalizedEmail);
        return Result<TokenDto>.Success(tokenDto, LoginSuccessMessage);
    }

    public async Task<Result> RegisterAsync(UserRegisterDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.Name)
            || string.IsNullOrWhiteSpace(dto.Email)
            || string.IsNullOrWhiteSpace(dto.Password))
        {
            return Result.Failure(InvalidRequestMessage);
        }

        var normalizedEmail = NormalizeEmail(dto.Email);
        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return Result.Failure("User already exists. Please use a different email.");
        }

        var user = mapper.Map<User>(dto);
        user.Id = Guid.NewGuid();
        user.Name = dto.Name.Trim();
        user.Email = normalizedEmail;
        user.PasswordHash = passwordHasher.Hash(dto.Password);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("User registered successfully: {Email}", normalizedEmail);
        return Result.Success(RegistrationSuccessMessage);
    }

    private static string NormalizeEmail(string email)
        => email.Trim().ToLowerInvariant();
}
