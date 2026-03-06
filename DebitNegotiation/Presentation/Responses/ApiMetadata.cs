namespace DebitNegotiation.Presentation.Responses;

/// <summary>
/// Metadata incluída em todas as respostas da API
/// </summary>
public class ApiMetadata
{
    /// <summary>Timestamp da resposta em formato ISO 8601</summary>
    public string Timestamp { get; set; }

    /// <summary>Versão da API</summary>
    public string Version { get; set; } = "1.0";

    /// <summary>ID único para rastreamento da requisição</summary>
    public string TraceId { get; set; }

    public ApiMetadata(string traceId)
    {
        Timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        TraceId = traceId;
    }
}

