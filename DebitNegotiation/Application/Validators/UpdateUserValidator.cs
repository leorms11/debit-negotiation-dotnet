using FluentValidation;
using DebitNegotiation.Application.DTOs.User;
using DebitNegotiation.Common.Constants;

namespace DebitNegotiation.Application.Validators;

/// <summary>
/// Validador para UpdateUserDto
/// </summary>
public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .Length(3, ApiConstants.UserNameMaxLength)
            .WithMessage($"Nome deve ter entre 3 e {ApiConstants.UserNameMaxLength} caracteres")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório")
            .EmailAddress().WithMessage("Email deve ser válido")
            .MaximumLength(ApiConstants.EmailMaxLength)
            .WithMessage($"Email não pode ter mais de {ApiConstants.EmailMaxLength} caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.TaxId)
            .NotEmpty().WithMessage("CPF/CNPJ é obrigatório")
            .Matches(@"^\d+$").WithMessage("CPF/CNPJ deve conter apenas números")
            .Length(11, 14).WithMessage("CPF/CNPJ deve ter 11 ou 14 dígitos")
            .When(x => !string.IsNullOrEmpty(x.TaxId));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefone é obrigatório")
            .Matches(@"^\d+$").WithMessage("Telefone deve conter apenas números")
            .Length(10, 15).WithMessage("Telefone deve ter entre 10 e 15 dígitos")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
    }
}
