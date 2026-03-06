using AutoMapper;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Common.Exceptions;

namespace DebitNegotiation.Application.Services;

/// <summary>
/// Serviço de negócio para operações com débitos
/// </summary>
public class DebitService : IDebitService
{
    private readonly IDebitRepository _debitRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public DebitService(IDebitRepository debitRepository, IUserRepository userRepository, IMapper mapper)
    {
        _debitRepository = debitRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Debit> CreateDebitAsync(Debit debit, CancellationToken cancellationToken = default)
    {
        // Verificar se o usuário existe
        var user = await _userRepository.GetByIdAsync(debit.UserId, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException("User", debit.UserId);
        }

        debit.Id = Guid.NewGuid();
        debit.Status = DebitStatus.PENDING;
        debit.CreatedAt = DateTime.UtcNow;
        debit.UpdatedAt = DateTime.UtcNow;

        await _debitRepository.AddAsync(debit, cancellationToken);
        await _debitRepository.SaveChangesAsync(cancellationToken);

        return debit;
    }

    public async Task<Debit?> GetDebitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var debit = await _debitRepository.GetByIdAsync(id, cancellationToken);
        if (debit == null)
        {
            throw new EntityNotFoundException("Debit", id);
        }

        return debit;
    }

    public async Task<IEnumerable<Debit>> GetAllDebitsAsync(CancellationToken cancellationToken = default)
    {
        return await _debitRepository.GetAllAsync(cancellationToken);
    }

    public async Task<Debit> UpdateDebitAsync(Guid id, Debit debit, CancellationToken cancellationToken = default)
    {
        var existingDebit = await _debitRepository.GetByIdAsync(id, cancellationToken);
        if (existingDebit == null)
        {
            throw new EntityNotFoundException("Debit", id);
        }

        existingDebit.Amount = debit.Amount > 0 ? debit.Amount : existingDebit.Amount;
        existingDebit.DueDate = debit.DueDate != default ? debit.DueDate : existingDebit.DueDate;
        existingDebit.Status = debit.Status;
        existingDebit.Description = debit.Description ?? existingDebit.Description;
        existingDebit.UpdatedAt = DateTime.UtcNow;

        await _debitRepository.UpdateAsync(existingDebit, cancellationToken);
        await _debitRepository.SaveChangesAsync(cancellationToken);

        return existingDebit;
    }

    public async Task DeleteDebitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var debit = await _debitRepository.GetByIdAsync(id, cancellationToken);
        if (debit == null)
        {
            throw new EntityNotFoundException("Debit", id);
        }

        await _debitRepository.DeleteAsync(debit, cancellationToken);
        await _debitRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Debit>> GetDebitsByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Verificar se o usuário existe
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException("User", userId);
        }

        return await _debitRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<Debit?> GetDebitWithNegotiationsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var debit = await _debitRepository.GetWithNegotiationsAsync(id, cancellationToken);
        if (debit == null)
        {
            throw new EntityNotFoundException("Debit", id);
        }

        return debit;
    }
}

