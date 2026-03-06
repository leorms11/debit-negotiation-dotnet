namespace DebitNegotiation.Domain.Interfaces.Services;

/// <summary>
/// Interface para serviço de negociações
/// </summary>
public interface INegotiationService
{
    /// <summary>Criar uma nova negociação</summary>
    Task<NegotiationSession> CreateNegotiationAsync(NegotiationSession negotiation, CancellationToken cancellationToken = default);

    /// <summary>Obter negociação por ID</summary>
    Task<NegotiationSession?> GetNegotiationAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter todas as negociações</summary>
    Task<IEnumerable<NegotiationSession>> GetAllNegotiationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Atualizar uma negociação existente</summary>
    Task<NegotiationSession> UpdateNegotiationAsync(Guid id, NegotiationSession negotiation, CancellationToken cancellationToken = default);

    /// <summary>Deletar uma negociação</summary>
    Task DeleteNegotiationAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter negociações de um débito específico</summary>
    Task<IEnumerable<NegotiationSession>> GetNegotiationsByDebitAsync(Guid debitId, CancellationToken cancellationToken = default);

    /// <summary>Obter negociação com seus dados de débito</summary>
    Task<NegotiationSession?> GetNegotiationWithDebitAsync(Guid id, CancellationToken cancellationToken = default);
}

