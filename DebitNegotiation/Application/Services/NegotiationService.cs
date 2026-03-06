using AutoMapper;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Common.Exceptions;

namespace DebitNegotiation.Application.Services;

/// <summary>
/// Serviço de negócio para operações com negociações
/// </summary>
public class NegotiationService : INegotiationService
{
    private readonly INegotiationRepository _negotiationRepository;
    private readonly IDebitRepository _debitRepository;
    private readonly IMapper _mapper;

    public NegotiationService(INegotiationRepository negotiationRepository, IDebitRepository debitRepository, IMapper mapper)
    {
        _negotiationRepository = negotiationRepository;
        _debitRepository = debitRepository;
        _mapper = mapper;
    }

    public async Task<NegotiationSession> CreateNegotiationAsync(NegotiationSession negotiation, CancellationToken cancellationToken = default)
    {
        // Verificar se o débito existe
        var debit = await _debitRepository.GetByIdAsync(negotiation.DebitId, cancellationToken);
        if (debit == null)
        {
            throw new EntityNotFoundException("Debit", negotiation.DebitId);
        }

        negotiation.Id = Guid.NewGuid();
        negotiation.Status = NegotiationStatus.INITIATED;
        negotiation.StartDate = DateTime.UtcNow;
        negotiation.CreatedAt = DateTime.UtcNow;
        negotiation.UpdatedAt = DateTime.UtcNow;

        await _negotiationRepository.AddAsync(negotiation, cancellationToken);
        await _negotiationRepository.SaveChangesAsync(cancellationToken);

        return negotiation;
    }

    public async Task<NegotiationSession?> GetNegotiationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var negotiation = await _negotiationRepository.GetByIdAsync(id, cancellationToken);
        if (negotiation == null)
        {
            throw new EntityNotFoundException("NegotiationSession", id);
        }

        return negotiation;
    }

    public async Task<IEnumerable<NegotiationSession>> GetAllNegotiationsAsync(CancellationToken cancellationToken = default)
    {
        return await _negotiationRepository.GetAllAsync(cancellationToken);
    }

    public async Task<NegotiationSession> UpdateNegotiationAsync(Guid id, NegotiationSession negotiation, CancellationToken cancellationToken = default)
    {
        var existingNegotiation = await _negotiationRepository.GetByIdAsync(id, cancellationToken);
        if (existingNegotiation == null)
        {
            throw new EntityNotFoundException("NegotiationSession", id);
        }

        existingNegotiation.Status = negotiation.Status;
        existingNegotiation.ProposedAmount = negotiation.ProposedAmount ?? existingNegotiation.ProposedAmount;
        existingNegotiation.Notes = negotiation.Notes ?? existingNegotiation.Notes;
        existingNegotiation.UpdatedAt = DateTime.UtcNow;

        // Se o status é COMPLETED, definir EndDate
        if (negotiation.Status == NegotiationStatus.COMPLETED)
        {
            existingNegotiation.EndDate = DateTime.UtcNow;
        }

        await _negotiationRepository.UpdateAsync(existingNegotiation, cancellationToken);
        await _negotiationRepository.SaveChangesAsync(cancellationToken);

        return existingNegotiation;
    }

    public async Task DeleteNegotiationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var negotiation = await _negotiationRepository.GetByIdAsync(id, cancellationToken);
        if (negotiation == null)
        {
            throw new EntityNotFoundException("NegotiationSession", id);
        }

        await _negotiationRepository.DeleteAsync(negotiation, cancellationToken);
        await _negotiationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<NegotiationSession>> GetNegotiationsByDebitAsync(Guid debitId, CancellationToken cancellationToken = default)
    {
        // Verificar se o débito existe
        var debit = await _debitRepository.GetByIdAsync(debitId, cancellationToken);
        if (debit == null)
        {
            throw new EntityNotFoundException("Debit", debitId);
        }

        return await _negotiationRepository.GetByDebitIdAsync(debitId, cancellationToken);
    }

    public async Task<NegotiationSession?> GetNegotiationWithDebitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var negotiation = await _negotiationRepository.GetWithDebitAsync(id, cancellationToken);
        if (negotiation == null)
        {
            throw new EntityNotFoundException("NegotiationSession", id);
        }

        return negotiation;
    }
}

