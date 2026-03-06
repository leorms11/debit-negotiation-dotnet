namespace DebitNegotiation.Application.DTOs.Debit;

/// <summary>
/// DTO para atualizar um débito
/// </summary>
public class UpdateDebitDto
{
    /// <summary>Valor do débito em reais</summary>
    public decimal? Amount { get; set; }

    /// <summary>Data de vencimento do débito</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Status do débito</summary>
    public string? Status { get; set; }

    /// <summary>Descrição do débito</summary>
    public string? Description { get; set; }
}

