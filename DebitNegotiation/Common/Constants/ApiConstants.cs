namespace DebitNegotiation.Common.Constants;

/// <summary>
/// Constantes da API
/// </summary>
public static class ApiConstants
{
    /// <summary>Versão da API</summary>
    public const string ApiVersion = "1.0";

    /// <summary>Prefixo de rotas da API</summary>
    public const string ApiRoutePrefix = "api";

    /// <summary>Versão no prefixo de rotas</summary>
    public const string ApiRouteVersion = "v1";

    /// <summary>Comprimento máximo do nome de um usuário</summary>
    public const int UserNameMaxLength = 255;

    /// <summary>Comprimento máximo do email</summary>
    public const int EmailMaxLength = 255;

    /// <summary>Comprimento exato do CPF</summary>
    public const int CpfLength = 11;

    /// <summary>Comprimento máximo do CNPJ</summary>
    public const int CnpjMaxLength = 14;

    /// <summary>Comprimento máximo de descrição</summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>Comprimento máximo de notas</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Valor mínimo para um débito</summary>
    public const decimal MinDebitAmount = 0.01m;

    /// <summary>Valor máximo para um débito</summary>
    public const decimal MaxDebitAmount = 999999999.99m;
}

