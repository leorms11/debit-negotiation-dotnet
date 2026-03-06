namespace DebitNegotiation.Domain.Interfaces.Services;

/// <summary>
/// Interface para serviço de débitos
/// </summary>
public interface IDebitService
{
    /// <summary>Criar um novo débito</summary>
    Task<Debit> CreateDebitAsync(Debit debit, CancellationToken cancellationToken = default);

    /// <summary>Obter débito por ID</summary>
    Task<Debit?> GetDebitAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter todos os débitos</summary>
    Task<IEnumerable<Debit>> GetAllDebitsAsync(CancellationToken cancellationToken = default);

    /// <summary>Atualizar um débito existente</summary>
    Task<Debit> UpdateDebitAsync(Guid id, Debit debit, CancellationToken cancellationToken = default);

    /// <summary>Deletar um débito</summary>
    Task DeleteDebitAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter débitos de um usuário específico</summary>
    Task<IEnumerable<Debit>> GetDebitsByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Obter débito com suas negociações</summary>
    Task<Debit?> GetDebitWithNegotiationsAsync(Guid id, CancellationToken cancellationToken = default);
}

