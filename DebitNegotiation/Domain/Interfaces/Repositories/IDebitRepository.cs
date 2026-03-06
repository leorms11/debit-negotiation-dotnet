namespace DebitNegotiation.Domain.Interfaces.Repositories;

/// <summary>
/// Interface para repositório de débitos
/// </summary>
public interface IDebitRepository : IRepository<Debit>
{
    /// <summary>Obter débitos de um usuário específico</summary>
    Task<IEnumerable<Debit>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Obter débito com suas negociações</summary>
    Task<Debit?> GetWithNegotiationsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter débitos por status</summary>
    Task<IEnumerable<Debit>> GetByStatusAsync(DebitStatus status, CancellationToken cancellationToken = default);
}

