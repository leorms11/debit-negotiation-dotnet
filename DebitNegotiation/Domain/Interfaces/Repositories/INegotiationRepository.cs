namespace DebitNegotiation.Domain.Interfaces.Repositories;

/// <summary>
/// Interface para repositório de negociações
/// </summary>
public interface INegotiationRepository : IRepository<NegotiationSession>
{
    /// <summary>Obter negociações de um débito específico</summary>
    Task<IEnumerable<NegotiationSession>> GetByDebitIdAsync(Guid debitId, CancellationToken cancellationToken = default);

    /// <summary>Obter negociações por status</summary>
    Task<IEnumerable<NegotiationSession>> GetByStatusAsync(NegotiationStatus status, CancellationToken cancellationToken = default);

    /// <summary>Obter negociação com seus dados de débito</summary>
    Task<NegotiationSession?> GetWithDebitAsync(Guid id, CancellationToken cancellationToken = default);
}

