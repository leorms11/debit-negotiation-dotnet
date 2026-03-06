namespace DebitNegotiation.Common.Exceptions;

/// <summary>
/// Exceção para erros de validação
/// </summary>
public class ValidationException : ApiException
{
    /// <summary>Dicionário de erros por campo</summary>
    public Dictionary<string, string[]> Errors { get; set; } = new();

    public ValidationException(string message)
        : base(message, "VALIDATION_ERROR")
    {
    }

    public ValidationException(string message, Dictionary<string, string[]> errors)
        : base(message, "VALIDATION_ERROR")
    {
        Errors = errors;
    }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("Um ou mais erros de validação ocorreram", "VALIDATION_ERROR")
    {
        Errors = errors;
    }
}

