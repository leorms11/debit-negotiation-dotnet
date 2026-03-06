namespace DebitNegotiation.Common.Exceptions;

/// <summary>
/// Exceção base para a API
/// </summary>
public class ApiException : Exception
{
    /// <summary>Código de erro da API</summary>
    public string ErrorCode { get; set; }

    /// <summary>Detalhes adicionais do erro</summary>
    public string? Details { get; set; }

    public ApiException(string message, string errorCode = "INTERNAL_ERROR", string? details = null)
        : base(message)
    {
        ErrorCode = errorCode;
        Details = details;
    }

    public ApiException(string message, Exception innerException, string errorCode = "INTERNAL_ERROR")
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

