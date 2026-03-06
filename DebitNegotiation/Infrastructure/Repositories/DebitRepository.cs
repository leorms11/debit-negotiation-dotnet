using Microsoft.EntityFrameworkCore;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Infrastructure.Data;

namespace DebitNegotiation.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de débitos
/// </summary>
public class DebitRepository : RepositoryBase<Debit>, IDebitRepository
{
    public DebitRepository(DebitNegotiationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Debit>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => d.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Debit?> GetWithNegotiationsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.NegotiationSessions)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Debit>> GetByStatusAsync(DebitStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(d => d.Status == status)
            .ToListAsync(cancellationToken);
    }
}

