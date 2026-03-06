namespace DebitNegotiation.Application.DTOs.Negotiation;

/// <summary>
/// DTO para atualizar uma negociação
/// </summary>
public class UpdateNegotiationDto
{
    /// <summary>Status da negociação</summary>
    public string? Status { get; set; }

    /// <summary>Valor proposto para o débito na negociação</summary>
    public decimal? ProposedAmount { get; set; }

    /// <summary>Observações sobre a negociação</summary>
    public string? Notes { get; set; }
}

