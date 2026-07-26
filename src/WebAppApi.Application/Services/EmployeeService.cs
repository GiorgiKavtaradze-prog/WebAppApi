using AutoMapper;
using Microsoft.Extensions.Logging;
using WebAppApi.Application.Abstractions.Persistence;
using WebAppApi.Application.Abstractions.Services;
using WebAppApi.Application.DTOs.Employees;
using WebAppApi.Domain.Common;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Application.Services;

public sealed class EmployeeService(
    IEmployeeRepository employeeRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<EmployeeService> logger) : IEmployeeService
{
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    private const string InvalidRequestMessage = "Please provide all required details.";

    public async Task<PagedResult<EmployeeDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber <= 0 ? DefaultPageNumber : pageNumber;
        pageSize = pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

        var totalCount = await employeeRepository.CountAsync(cancellationToken);
        var employees = await employeeRepository.GetPagedAsync(pageNumber, pageSize, cancellationToken);
        var items = mapper.Map<List<EmployeeDto>>(employees);

        logger.LogInformation("Retrieved {Count} employees (page {PageNumber})", items.Count, pageNumber);
        return PagedResult<EmployeeDto>.Success(
            items,
            pageNumber,
            pageSize,
            totalCount,
            "Employees retrieved successfully.");
    }

    public async Task<Result<EmployeeDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            logger.LogWarning("Employee not found with ID: {Id}", id);
            return Result<EmployeeDto>.Failure("Employee not found");
        }

        logger.LogInformation("Retrieved employee with ID: {Id}", id);
        return Result<EmployeeDto>.Success(mapper.Map<EmployeeDto>(employee), "Employee retrieved successfully");
    }

    public async Task<Result> CreateAsync(EmployeeCreateDto employee, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(employee);

        if (string.IsNullOrWhiteSpace(employee.Name) || string.IsNullOrWhiteSpace(employee.EmailAddress))
        {
            return Result.Failure(InvalidRequestMessage);
        }

        var normalizedEmail = NormalizeEmail(employee.EmailAddress);
        if (await employeeRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return Result.Failure("Employee already exists with the same email address");
        }

        var entity = mapper.Map<Employee>(employee);
        entity.Id = Guid.NewGuid();
        entity.CreatedDate = DateTime.UtcNow;
        entity.LastModifiedDate = null;
        entity.Name = employee.Name.Trim();
        entity.EmailAddress = normalizedEmail;
        entity.Position = employee.Position?.Trim();
        entity.Department = employee.Department?.Trim();

        await employeeRepository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created employee with email: {Email}", normalizedEmail);
        return Result.Success("Employee created successfully.");
    }

    public async Task<Result> UpdateAsync(EmployeeUpdateDto employee, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(employee);

        var existing = await employeeRepository.GetByIdAsync(employee.Id, cancellationToken);
        if (existing is null)
        {
            return Result.Failure("Employee not found with this ID");
        }

        if (!string.IsNullOrWhiteSpace(employee.EmailAddress))
        {
            var normalizedEmail = NormalizeEmail(employee.EmailAddress);
            if (normalizedEmail != existing.EmailAddress &&
                await employeeRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
            {
                return Result.Failure("Another employee already exists with this email address");
            }
            existing.EmailAddress = normalizedEmail;
        }

        existing.Position = string.IsNullOrWhiteSpace(employee.Position) ? existing.Position : employee.Position.Trim();
        existing.DateOfBirth = employee.DOB ?? existing.DateOfBirth;
        existing.Name = string.IsNullOrWhiteSpace(employee.Name) ? existing.Name : employee.Name.Trim();
        existing.Department = string.IsNullOrWhiteSpace(employee.Department) ? existing.Department : employee.Department.Trim();
        existing.LastModifiedDate = DateTime.UtcNow;

        employeeRepository.Update(existing);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated employee with ID: {Id}", employee.Id);
        return Result.Success("Employee updated successfully.");
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found with this ID");
        }

        employeeRepository.Remove(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deleted employee with ID: {Id}", id);
        return Result.Success("Employee deleted successfully.");
    }

    private static string NormalizeEmail(string email)
        => email.Trim().ToLowerInvariant();
}