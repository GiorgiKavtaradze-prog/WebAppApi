using WebAppApi.Application.DTOs.Employees;
using WebAppApi.Domain.Common;

namespace WebAppApi.Application.Abstractions.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<Result<EmployeeDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result> CreateAsync(EmployeeCreateDto employee, CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(EmployeeUpdateDto employee, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
