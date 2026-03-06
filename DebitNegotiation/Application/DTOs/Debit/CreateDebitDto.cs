namespace DebitNegotiation.Application.DTOs.Debit;

/// <summary>
/// DTO para criar um novo débito
/// </summary>
public class CreateDebitDto
{
    /// <summary>Identificador do usuário que tem o débito</summary>
    public Guid UserId { get; set; }

    /// <summary>Valor do débito em reais</summary>
    public decimal Amount { get; set; }

    /// <summary>Data de vencimento do débito</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Descrição do débito</summary>
    public string Description { get; set; } = string.Empty;
}

