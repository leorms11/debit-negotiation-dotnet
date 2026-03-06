using FluentValidation;
using DebitNegotiation.Application.DTOs.Debit;
using DebitNegotiation.Common.Constants;

namespace DebitNegotiation.Application.Validators;

/// <summary>
/// Validador para CreateDebitDto
/// </summary>
public class CreateDebitValidator : AbstractValidator<CreateDebitDto>
{
    public CreateDebitValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId é obrigatório");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(ApiConstants.MinDebitAmount)
            .WithMessage($"Valor do débito deve ser no mínimo {ApiConstants.MinDebitAmount}")
            .LessThanOrEqualTo(ApiConstants.MaxDebitAmount)
            .WithMessage($"Valor do débito não pode exceder {ApiConstants.MaxDebitAmount}");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Data de vencimento é obrigatória")
            .GreaterThanOrEqualTo(DateTime.UtcNow).WithMessage("Data de vencimento deve ser no futuro");

        RuleFor(x => x.Description)
            .MaximumLength(ApiConstants.DescriptionMaxLength)
            .WithMessage($"Descrição não pode ter mais de {ApiConstants.DescriptionMaxLength} caracteres");
    }
}

