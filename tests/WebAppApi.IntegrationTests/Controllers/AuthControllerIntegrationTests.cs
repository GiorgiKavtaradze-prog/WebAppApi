using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using WebAppApi.Api.Contracts;
using WebAppApi.Application.DTOs.Auth;
using Xunit;

namespace WebAppApi.IntegrationTests.Controllers;

public sealed class AuthControllerIntegrationTests(CustomWebApplicationFactory<Program> factory)
    : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_And_Login_Flow_ShouldSucceed()
    {
        var registerDto = new UserRegisterDto
        {
            Name = "Integration User",
            Email = "integration@example.com",
            Password = "SecurePassword123!"
        };

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/Auth/register", registerDto);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var loginDto = new UserLoginDto
        {
            Email = "integration@example.com",
            Password = "SecurePassword123!"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/v1/Auth/login", loginDto);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await loginResponse.Content.ReadFromJsonAsync<ResponseResult<TokenDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Token.Should().NotBeNullOrWhiteSpace();
    }
}
