namespace DebitNegotiation.Domain.Interfaces.Repositories;

/// <summary>
/// Interface genérica para repositórios
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>Obter entidade por ID</summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obter todas as entidades</summary>
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Adicionar uma nova entidade</summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Atualizar uma entidade existente</summary>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Deletar uma entidade</summary>
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Verificar se uma entidade existe</summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Salvar mudanças no banco de dados</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

