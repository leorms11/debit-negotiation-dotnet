namespace DebitNegotiation.Domain.Interfaces.Repositories;

/// <summary>
/// Interface para repositório de usuários
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Obter usuário por email</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Obter usuário por CPF/CNPJ</summary>
    Task<User?> GetByTaxIdAsync(string taxId, CancellationToken cancellationToken = default);

    /// <summary>Obter usuário com seus débitos</summary>
    Task<User?> GetWithDebitsAsync(Guid id, CancellationToken cancellationToken = default);
}

