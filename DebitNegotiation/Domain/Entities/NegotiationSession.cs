namespace DebitNegotiation.Domain.Entities;

/// <summary>
/// Entidade que representa uma sessão de negociação de débito
/// </summary>
public class NegotiationSession
{
    /// <summary>Identificador único da sessão de negociação</summary>
    public Guid Id { get; set; }

    /// <summary>Identificador do débito que está sendo negociado</summary>
    public Guid DebitId { get; set; }

    /// <summary>Débito associado à negociação</summary>
    public Debit? Debit { get; set; }

    /// <summary>Status da negociação</summary>
    public NegotiationStatus Status { get; set; } = NegotiationStatus.INITIATED;

    /// <summary>Data de início da negociação</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Data de término da negociação (quando finalizada)</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Valor proposto para o débito na negociação</summary>
    public decimal? ProposedAmount { get; set; }

    /// <summary>Observações sobre a negociação</summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>Data de criação do registro</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Data da última atualização</summary>
    public DateTime UpdatedAt { get; set; }
}

