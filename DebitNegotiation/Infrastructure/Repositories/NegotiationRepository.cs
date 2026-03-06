using Microsoft.EntityFrameworkCore;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Infrastructure.Data;

namespace DebitNegotiation.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de negociações
/// </summary>
public class NegotiationRepository : RepositoryBase<NegotiationSession>, INegotiationRepository
{
    public NegotiationRepository(DebitNegotiationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<NegotiationSession>> GetByDebitIdAsync(Guid debitId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ns => ns.DebitId == debitId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<NegotiationSession>> GetByStatusAsync(NegotiationStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ns => ns.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<NegotiationSession?> GetWithDebitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ns => ns.Debit)
            .FirstOrDefaultAsync(ns => ns.Id == id, cancellationToken);
    }
}

