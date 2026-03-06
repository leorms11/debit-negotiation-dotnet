using Microsoft.EntityFrameworkCore;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Infrastructure.Data;

namespace DebitNegotiation.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de usuários
/// </summary>
public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(DebitNegotiationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByTaxIdAsync(string taxId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.TaxId == taxId, cancellationToken);
    }

    public async Task<User?> GetWithDebitsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.Debits)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}

