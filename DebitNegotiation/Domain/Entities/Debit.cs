namespace DebitNegotiation.Domain.Entities;

/// <summary>
/// Entidade que representa um débito de um usuário
/// </summary>
public class Debit
{
    /// <summary>Identificador único do débito</summary>
    public Guid Id { get; set; }

    /// <summary>Identificador do usuário que tem o débito</summary>
    public Guid UserId { get; set; }

    /// <summary>Usuário associado ao débito</summary>
    public User? User { get; set; }

    /// <summary>Valor do débito em reais</summary>
    public decimal Amount { get; set; }

    /// <summary>Data de vencimento do débito</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Status atual do débito</summary>
    public DebitStatus Status { get; set; } = DebitStatus.PENDING;

    /// <summary>Descrição do débito</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Data de criação do débito</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Data da última atualização</summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>Sessões de negociação associadas a este débito</summary>
    public ICollection<NegotiationSession> NegotiationSessions { get; set; } = new List<NegotiationSession>();
}

