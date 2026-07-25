using Microsoft.EntityFrameworkCore;
using WebAppApi.Application.Abstractions.Persistence;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Infrastructure.Persistence.Repositories;

public sealed class EmployeeRepository(AppDbContext context) : IEmployeeRepository
{
    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => context.Employees.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Employee>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Employees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => context.Employees.FirstOrDefaultAsync(x => x.EmailAddress == email, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => context.Employees.AsNoTracking().AnyAsync(x => x.EmailAddress == email, cancellationToken);

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
        => await context.Employees.AddAsync(employee, cancellationToken);

    public void Update(Employee employee)
        => context.Employees.Update(employee);

    public void Remove(Employee employee)
        => context.Employees.Remove(employee);
}
