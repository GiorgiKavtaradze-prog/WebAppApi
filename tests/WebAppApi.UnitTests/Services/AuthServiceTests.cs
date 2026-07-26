using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WebAppApi.Application.Abstractions.Security;
using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Application.Mapping;
using WebAppApi.Application.Options;
using WebAppApi.Application.Services;
using WebAppApi.Domain.Entities;
using WebAppApi.Infrastructure.Persistence;
using WebAppApi.Infrastructure.Persistence.Repositories;
using WebAppApi.Infrastructure.Security;
using Xunit;

namespace WebAppApi.UnitTests.Services;

public sealed class AuthServiceTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<UserMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public async Task RegisterAsync_WithValidData_ReturnsSuccess()
    {
        await using var context = CreateContext();
        var sut = CreateSut(context);

        var result = await sut.RegisterAsync(new UserRegisterDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "Password123"
        });

        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User registered successfully.");
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ReturnsFailure()
    {
        await using var context = CreateContext();
        var sut = CreateSut(context);
        var dto = new UserRegisterDto
        {
            Name = "Test User",
            Email = "duplicate@example.com",
            Password = "Password123"
        };

        await sut.RegisterAsync(dto);
        var result = await sut.RegisterAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("already exists");
    }

    [Fact]
    public async Task RegisterAsync_WithMissingFields_ReturnsFailure()
    {
        await using var context = CreateContext();
        var sut = CreateSut(context);

        var result = await sut.RegisterAsync(new UserRegisterDto
        {
            Name = " ",
            Email = "test@example.com",
            Password = "Password123"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Please provide all required details.");
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        await using var context = CreateContext();
        var passwordHasher = new AspNetPasswordHasher();
        await context.AccountUsers.AddAsync(new User
        {
            Id = Guid.NewGuid(),
            Name = "Existing User",
            Email = "login@example.com",
            PasswordHash = passwordHasher.Hash("Password123")
        });
        await context.SaveChangesAsync();

        var sut = CreateSut(context, passwordHasher);
        var result = await sut.LoginAsync(new UserLoginDto
        {
            Email = "login@example.com",
            Password = "Password123"
        });

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Token.Should().NotBeNullOrWhiteSpace();
        result.Message.Should().Be("Login successful.");
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsFailure()
    {
        await using var context = CreateContext();
        var passwordHasher = new AspNetPasswordHasher();
        await context.AccountUsers.AddAsync(new User
        {
            Id = Guid.NewGuid(),
            Name = "Existing User",
            Email = "login@example.com",
            PasswordHash = passwordHasher.Hash("Password123")
        });
        await context.SaveChangesAsync();

        var sut = CreateSut(context, passwordHasher);
        var result = await sut.LoginAsync(new UserLoginDto
        {
            Email = "login@example.com",
            Password = "WrongPassword123"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid password.");
    }

    [Fact]
    public async Task LoginAsync_WithUnknownUser_ReturnsFailure()
    {
        await using var context = CreateContext();
        var sut = CreateSut(context);

        var result = await sut.LoginAsync(new UserLoginDto
        {
            Email = "missing@example.com",
            Password = "Password123"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("not found");
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static AuthService CreateSut(AppDbContext context, IPasswordHasher? passwordHasher = null)
    {
        passwordHasher ??= new AspNetPasswordHasher();
        var jwt = Options.Create(new JwtSettings
        {
            Issuer = "webapp-client",
            Audience = "webapp-backend",
            Key = "04b83dfe0e9dadbc32f4354525b521412f0527beff39812c0dcf602aa1b5a648",
            ExpiresInMinutes = 30
        });

        return new AuthService(
            new UserRepository(context),
            context,
            passwordHasher,
            new JwtTokenGenerator(jwt),
            Mapper,
            NullLogger<AuthService>.Instance);
    }
}
