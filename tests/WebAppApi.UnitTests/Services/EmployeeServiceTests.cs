using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using WebAppApi.Application.Abstractions.Persistence;
using WebAppApi.Application.DTOs.Employees;
using WebAppApi.Application.Mapping;
using WebAppApi.Application.Services;
using WebAppApi.Domain.Entities;
using Xunit;

namespace WebAppApi.UnitTests.Services;

public sealed class EmployeeServiceTests
{
    private readonly IMapper _mapper;

    public EmployeeServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<EmployeeMappingProfile>(), NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsSuccess()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        repository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);

        var result = await sut.CreateAsync(new EmployeeCreateDto
        {
            Name = "Alice",
            EmailAddress = "alice@company.com",
            Position = "Engineer",
            Department = "IT",
            DOB = new DateOnly(1990, 1, 1)
        });

        result.IsSuccess.Should().BeTrue();
        await repository.Received(1).AddAsync(Arg.Any<Employee>(), Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateEmail_ReturnsFailure()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        repository.ExistsByEmailAsync("alice@company.com", Arg.Any<CancellationToken>()).Returns(true);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);

        var result = await sut.CreateAsync(new EmployeeCreateDto
        {
            Name = "Alice",
            EmailAddress = "alice@company.com"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("already exists");
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsFailure()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var id = Guid.NewGuid();
        repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Employee?)null);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);
        var result = await sut.GetByIdAsync(id);

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Employee not found");
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsSuccess()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            Name = "Alice",
            EmailAddress = "alice@company.com",
            CreatedDate = DateTime.UtcNow
        };
        repository.GetByIdAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(employee);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);
        var result = await sut.DeleteAsync(employee.Id);

        result.IsSuccess.Should().BeTrue();
        repository.Received(1).Remove(employee);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        await using var context = new WebAppApi.Infrastructure.Persistence.AppDbContext(
            new DbContextOptionsBuilder<WebAppApi.Infrastructure.Persistence.AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        context.Employees.AddRange(
            new Employee { Id = Guid.NewGuid(), Name = "Bob", EmailAddress = "bob@x.com", CreatedDate = DateTime.UtcNow },
            new Employee { Id = Guid.NewGuid(), Name = "Ann", EmailAddress = "ann@x.com", CreatedDate = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var sut = new EmployeeService(
            new WebAppApi.Infrastructure.Persistence.Repositories.EmployeeRepository(context),
            context,
            _mapper,
            NullLogger<EmployeeService>.Instance);

        var result = await sut.GetAllAsync(pageNumber: 1, pageSize: 10);

        result.IsSuccess.Should().BeTrue();
        result.TotalCount.Should().Be(2);
        result.Data.Should().HaveCount(2);
        result.Data[0].Name.Should().Be("Ann");
    }

    [Fact]
    public async Task UpdateAsync_WithValidId_ReturnsSuccess()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var employeeId = Guid.NewGuid();
        var existing = new Employee
        {
            Id = employeeId,
            Name = "Alice",
            EmailAddress = "alice@company.com",
            CreatedDate = DateTime.UtcNow
        };
        repository.GetByIdAsync(employeeId, Arg.Any<CancellationToken>()).Returns(existing);
        repository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);

        var result = await sut.UpdateAsync(new EmployeeUpdateDto
        {
            Id = employeeId,
            Name = "Alice Smith",
            Position = "Senior Engineer"
        });

        result.IsSuccess.Should().BeTrue();
        existing.Name.Should().Be("Alice Smith");
        existing.Position.Should().Be("Senior Engineer");
        repository.Received(1).Update(existing);
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WithMissingId_ReturnsFailure()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var employeeId = Guid.NewGuid();
        repository.GetByIdAsync(employeeId, Arg.Any<CancellationToken>()).Returns((Employee?)null);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);

        var result = await sut.UpdateAsync(new EmployeeUpdateDto
        {
            Id = employeeId,
            Name = "Alice Smith"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("not found");
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateEmail_ReturnsFailure()
    {
        var repository = Substitute.For<IEmployeeRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var employeeId = Guid.NewGuid();
        var existing = new Employee
        {
            Id = employeeId,
            Name = "Alice",
            EmailAddress = "alice@company.com",
            CreatedDate = DateTime.UtcNow
        };
        repository.GetByIdAsync(employeeId, Arg.Any<CancellationToken>()).Returns(existing);
        repository.ExistsByEmailAsync("bob@company.com", Arg.Any<CancellationToken>()).Returns(true);

        var sut = new EmployeeService(repository, unitOfWork, _mapper, NullLogger<EmployeeService>.Instance);

        var result = await sut.UpdateAsync(new EmployeeUpdateDto
        {
            Id = employeeId,
            EmailAddress = "bob@company.com"
        });

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("already exists");
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}