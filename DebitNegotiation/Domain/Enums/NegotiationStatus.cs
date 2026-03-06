namespace DebitNegotiation.Domain.Enums;

/// <summary>
/// Status de uma sessão de negociação
/// </summary>
public enum NegotiationStatus
{
    /// <summary>Negociação iniciada</summary>
    INITIATED = 0,

    /// <summary>Negociação em progresso</summary>
    IN_PROGRESS = 1,

    /// <summary>Negociação concluída com sucesso</summary>
    COMPLETED = 2,

    /// <summary>Negociação cancelada</summary>
    CANCELLED = 3,

    /// <summary>Negociação expirada</summary>
    EXPIRED = 4
}

