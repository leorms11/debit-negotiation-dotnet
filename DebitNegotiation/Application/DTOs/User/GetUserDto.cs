namespace DebitNegotiation.Application.DTOs.User;

/// <summary>
/// DTO para obter dados de um usuário
/// </summary>
public class GetUserDto
{
    /// <summary>Identificador único do usuário</summary>
    public Guid Id { get; set; }

    /// <summary>Nome completo do usuário</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Endereço de email do usuário</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>CPF ou CNPJ do usuário</summary>
    public string TaxId { get; set; } = string.Empty;

    /// <summary>Telefone de contato</summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>Data de criação do cadastro</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Data da última atualização</summary>
    public DateTime UpdatedAt { get; set; }
}

