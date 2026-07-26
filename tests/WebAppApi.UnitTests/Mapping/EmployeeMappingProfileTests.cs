using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using WebAppApi.Application.DTOs.Employees;
using WebAppApi.Application.Mapping;
using WebAppApi.Domain.Entities;
using Xunit;

namespace WebAppApi.UnitTests.Mapping;

public sealed class EmployeeMappingProfileTests
{
    private readonly IMapper _mapper;

    public EmployeeMappingProfileTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<EmployeeMappingProfile>(), NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    [Fact]
    public void Map_Employee_To_EmployeeDto_ShouldMapPropertiesCorrectly()
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            Name = "John Doe",
            EmailAddress = "john@example.com",
            CreatedDate = DateTime.UtcNow,
            LastModifiedDate = DateTime.UtcNow.AddHours(1),
            DateOfBirth = new DateOnly(1985, 5, 20),
            Position = "Senior Developer",
            Department = "Engineering"
        };

        var dto = _mapper.Map<EmployeeDto>(employee);

        dto.Should().NotBeNull();
        dto.Id.Should().Be(employee.Id);
        dto.Name.Should().Be(employee.Name);
        dto.EmailAddress.Should().Be(employee.EmailAddress);
        dto.CreatedDate.Should().Be(employee.CreatedDate);
        dto.LastModifiedDate.Should().Be(employee.LastModifiedDate);
        dto.DOB.Should().Be(employee.DateOfBirth);
        dto.Position.Should().Be(employee.Position);
        dto.Department.Should().Be(employee.Department);
    }

    [Fact]
    public void Map_EmployeeCreateDto_To_Employee_ShouldMapPropertiesCorrectly()
    {
        var createDto = new EmployeeCreateDto
        {
            Name = "Jane Smith",
            EmailAddress = "jane@example.com",
            DOB = new DateOnly(1992, 10, 15),
            Position = "Product Owner",
            Department = "Product"
        };

        var employee = _mapper.Map<Employee>(createDto);

        employee.Should().NotBeNull();
        employee.Name.Should().Be(createDto.Name);
        employee.EmailAddress.Should().Be(createDto.EmailAddress);
        employee.DateOfBirth.Should().Be(createDto.DOB);
        employee.Position.Should().Be(createDto.Position);
        employee.Department.Should().Be(createDto.Department);
    }
}
