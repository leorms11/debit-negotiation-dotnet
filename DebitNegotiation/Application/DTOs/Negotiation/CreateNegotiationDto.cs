namespace DebitNegotiation.Application.DTOs.Negotiation;

/// <summary>
/// DTO para criar uma nova negociação
/// </summary>
public class CreateNegotiationDto
{
    /// <summary>Identificador do débito que está sendo negociado</summary>
    public Guid DebitId { get; set; }

    /// <summary>Valor proposto para o débito na negociação (opcional)</summary>
    public decimal? ProposedAmount { get; set; }

    /// <summary>Observações sobre a negociação</summary>
    public string Notes { get; set; } = string.Empty;
}

