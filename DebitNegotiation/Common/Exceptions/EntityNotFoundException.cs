namespace DebitNegotiation.Common.Exceptions;

/// <summary>
/// Exceção para quando uma entidade não é encontrada
/// </summary>
public class EntityNotFoundException : ApiException
{
    public EntityNotFoundException(string entityName, Guid id)
        : base($"{entityName} com ID '{id}' não encontrado(a)", "ENTITY_NOT_FOUND", $"Entity: {entityName}, ID: {id}")
    {
    }

    public EntityNotFoundException(string entityName, string identifier)
        : base($"{entityName} com identificador '{identifier}' não encontrado(a)", "ENTITY_NOT_FOUND", $"Entity: {entityName}, Identifier: {identifier}")
    {
    }
}

