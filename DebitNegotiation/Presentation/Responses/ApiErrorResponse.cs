namespace DebitNegotiation.Presentation.Responses;

/// <summary>
/// Resposta de erro da API
/// </summary>
public class ApiErrorResponse
{
    /// <summary>Código de erro único</summary>
    public string Code { get; set; }

    /// <summary>Mensagem de erro amigável</summary>
    public string Message { get; set; }

    /// <summary>Detalhes adicionais do erro (para debug)</summary>
    public string? Details { get; set; }

    /// <summary>Dicionário de erros de validação por campo</summary>
    public Dictionary<string, string[]>? ValidationErrors { get; set; }

    public ApiErrorResponse(string code, string message, string? details = null)
    {
        Code = code;
        Message = message;
        Details = details;
    }

    public ApiErrorResponse(string code, string message, Dictionary<string, string[]> validationErrors)
    {
        Code = code;
        Message = message;
        ValidationErrors = validationErrors;
    }
}

