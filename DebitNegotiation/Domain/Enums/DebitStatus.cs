namespace DebitNegotiation.Domain.Enums;

/// <summary>
/// Status de um débito
/// </summary>
public enum DebitStatus
{
    /// <summary>Débito pendente de negociação</summary>
    PENDING = 0,

    /// <summary>Débito em negociação ativa</summary>
    IN_NEGOTIATION = 1,

    /// <summary>Negociação aprovada</summary>
    APPROVED = 2,

    /// <summary>Negociação rejeitada</summary>
    REJECTED = 3,

    /// <summary>Débito pago</summary>
    PAID = 4,

    /// <summary>Débito cancelado</summary>
    CANCELLED = 5
}

