using Microsoft.EntityFrameworkCore;
using WebAppApi.Application.Abstractions.Persistence;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => context.AccountUsers.AsNoTracking().AnyAsync(x => x.Email == email, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => context.AccountUsers.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        => await context.AccountUsers.AddAsync(user, cancellationToken);
}
