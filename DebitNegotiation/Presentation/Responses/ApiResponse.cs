namespace DebitNegotiation.Presentation.Responses;

/// <summary>
/// Resposta padrão da API para sucesso
/// </summary>
public class ApiResponse<T>
{
    /// <summary>Dados retornados pela API</summary>
    public T? Data { get; set; }

    /// <summary>Sempre null em caso de sucesso</summary>
    public ApiErrorResponse? Error { get; set; }

    /// <summary>Metadata da resposta</summary>
    public ApiMetadata Meta { get; set; }

    public ApiResponse(T? data, string traceId)
    {
        Data = data;
        Error = null;
        Meta = new ApiMetadata(traceId);
    }

    public ApiResponse(T? data, ApiMetadata meta)
    {
        Data = data;
        Error = null;
        Meta = meta;
    }
}

/// <summary>
/// Resposta padrão da API sem dados (usado para respostas vazias)
/// </summary>
public class ApiResponse
{
    /// <summary>Sempre null em caso de sucesso</summary>
    public object? Error { get; set; }

    /// <summary>Metadata da resposta</summary>
    public ApiMetadata Meta { get; set; }

    public ApiResponse(string traceId)
    {
        Error = null;
        Meta = new ApiMetadata(traceId);
    }

    public ApiResponse(ApiMetadata meta)
    {
        Error = null;
        Meta = meta;
    }
}

