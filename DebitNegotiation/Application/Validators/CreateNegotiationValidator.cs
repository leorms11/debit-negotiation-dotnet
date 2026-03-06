using FluentValidation;
using DebitNegotiation.Application.DTOs.Negotiation;
using DebitNegotiation.Common.Constants;

namespace DebitNegotiation.Application.Validators;

/// <summary>
/// Validador para CreateNegotiationDto
/// </summary>
public class CreateNegotiationValidator : AbstractValidator<CreateNegotiationDto>
{
    public CreateNegotiationValidator()
    {
        RuleFor(x => x.DebitId)
            .NotEmpty().WithMessage("DebitId é obrigatório");

        RuleFor(x => x.ProposedAmount)
            .GreaterThan(0).WithMessage("Valor proposto deve ser maior que zero")
            .LessThanOrEqualTo(ApiConstants.MaxDebitAmount)
            .WithMessage($"Valor proposto não pode exceder {ApiConstants.MaxDebitAmount}")
            .When(x => x.ProposedAmount.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(ApiConstants.NotesMaxLength)
            .WithMessage($"Observações não podem ter mais de {ApiConstants.NotesMaxLength} caracteres");
    }
}

