namespace DebitNegotiation.Application.DTOs.Debit;

/// <summary>
/// DTO para obter dados de um débito
/// </summary>
public class GetDebitDto
{
    /// <summary>Identificador único do débito</summary>
    public Guid Id { get; set; }

    /// <summary>Identificador do usuário que tem o débito</summary>
    public Guid UserId { get; set; }

    /// <summary>Valor do débito em reais</summary>
    public decimal Amount { get; set; }

    /// <summary>Data de vencimento do débito</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Status atual do débito</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Descrição do débito</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Data de criação do débito</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Data da última atualização</summary>
    public DateTime UpdatedAt { get; set; }
}

