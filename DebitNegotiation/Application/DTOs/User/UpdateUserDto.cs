namespace DebitNegotiation.Application.DTOs.User;

/// <summary>
/// DTO para atualizar dados de um usuário
/// </summary>
public class UpdateUserDto
{
    /// <summary>Nome completo do usuário</summary>
    public string? Name { get; set; }

    /// <summary>Endereço de email do usuário</summary>
    public string? Email { get; set; }

    /// <summary>CPF ou CNPJ do usuário</summary>
    public string? TaxId { get; set; }

    /// <summary>Telefone de contato</summary>
    public string? PhoneNumber { get; set; }
}

