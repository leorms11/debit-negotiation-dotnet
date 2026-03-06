namespace DebitNegotiation.Domain.Interfaces.Services;

/// <summary>
/// Interface para serviço de usuários
/// </summary>
public interface IUserService
{
    /// <summary>Criar um novo usuário</summary>
    Task<User> CreateUserAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>Obter usuário por ID</summary>
    Task<User?> GetUserAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter todos os usuários</summary>
    Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>Atualizar um usuário existente</summary>
    Task<User> UpdateUserAsync(Guid id, User user, CancellationToken cancellationToken = default);

    /// <summary>Deletar um usuário</summary>
    Task DeleteUserAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter usuário com seus débitos</summary>
    Task<User?> GetUserWithDebitsAsync(Guid id, CancellationToken cancellationToken = default);
}

