using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using WebAppApi.Api.Contracts;
using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Application.DTOs.Employees;
using Xunit;

namespace WebAppApi.IntegrationTests.Controllers;

public sealed class EmployeeControllerIntegrationTests(CustomWebApplicationFactory<Program> factory)
    : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task AuthenticateAsync()
    {
        var registerDto = new UserRegisterDto
        {
            Name = "Employee Admin",
            Email = $"admin_{Guid.NewGuid()}@example.com",
            Password = "Password123!"
        };

        await _client.PostAsJsonAsync("/api/v1/Auth/register", registerDto);

        var loginDto = new UserLoginDto
        {
            Email = registerDto.Email,
            Password = registerDto.Password
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/v1/Auth/login", loginDto);
        var result = await loginResponse.Content.ReadFromJsonAsync<ResponseResult<TokenDto>>();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result!.Data!.Token);
    }

    [Fact]
    public async Task Employee_Crud_Flow_ShouldWorkAsExpected()
    {
        await AuthenticateAsync();

        var createDto = new EmployeeCreateDto
        {
            Name = "John Developer",
            EmailAddress = "john.dev@company.com",
            Position = "Backend Engineer",
            Department = "IT",
            DOB = new DateOnly(1995, 3, 20)
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/Employee", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var listResponse = await _client.GetAsync("/api/v1/Employee?pageNumber=1&pageSize=10");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var listResult = await listResponse.Content.ReadFromJsonAsync<ResponseResult<List<EmployeeDto>>>();
        listResult.Should().NotBeNull();
        listResult!.Data.Should().ContainSingle(e => e.EmailAddress == "john.dev@company.com");

        var createdEmployee = listResult.Data!.First(e => e.EmailAddress == "john.dev@company.com");

        var updateDto = new EmployeeUpdateDto
        {
            Id = createdEmployee.Id,
            Name = "John Senior Developer",
            Position = "Senior Backend Engineer"
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/Employee/{createdEmployee.Id}", updateDto);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/Employee/{createdEmployee.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
