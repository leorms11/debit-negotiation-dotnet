namespace DebitNegotiation.Application.DTOs.User;

/// <summary>
/// DTO para criar um novo usuário
/// </summary>
public class CreateUserDto
{
    /// <summary>Nome completo do usuário</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Endereço de email do usuário</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>CPF ou CNPJ do usuário</summary>
    public string TaxId { get; set; } = string.Empty;

    /// <summary>Telefone de contato (opcional)</summary>
    public string? PhoneNumber { get; set; }
}

