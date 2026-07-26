using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Application.Mapping;
using WebAppApi.Domain.Entities;
using Xunit;

namespace WebAppApi.UnitTests.Mapping;

public sealed class UserMappingProfileTests
{
    private readonly IMapper _mapper;

    public UserMappingProfileTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<UserMappingProfile>(), NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Fact]
    public void Map_UserRegisterDto_To_User_ShouldMapPropertiesCorrectly()
    {
        var dto = new UserRegisterDto
        {
            Name = "Alice Admin",
            Email = "admin@example.com",
            Password = "SecurePassword123!"
        };

        var user = _mapper.Map<User>(dto);

        user.Should().NotBeNull();
        user.Name.Should().Be(dto.Name);
        user.Email.Should().Be(dto.Email);
    }
}
