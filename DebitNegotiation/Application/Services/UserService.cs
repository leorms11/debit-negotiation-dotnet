using AutoMapper;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Common.Exceptions;

namespace DebitNegotiation.Application.Services;

/// <summary>
/// Serviço de negócio para operações com usuários
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<User> CreateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        // Verificar se email já existe
        var existingUserByEmail = await _userRepository.GetByEmailAsync(user.Email, cancellationToken);
        if (existingUserByEmail != null)
        {
            throw new ApiException(
                $"Um usuário com o email '{user.Email}' já existe",
                "USER_EMAIL_ALREADY_EXISTS",
                $"Email: {user.Email}");
        }

        // Verificar se TaxId já existe
        var existingUserByTaxId = await _userRepository.GetByTaxIdAsync(user.TaxId, cancellationToken);
        if (existingUserByTaxId != null)
        {
            throw new ApiException(
                $"Um usuário com o CPF/CNPJ '{user.TaxId}' já existe",
                "USER_TAX_ID_ALREADY_EXISTS",
                $"TaxId: {user.TaxId}");
        }

        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<User?> GetUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException("User", id);
        }

        return user;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetAllAsync(cancellationToken);
    }

    public async Task<User> UpdateUserAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (existingUser == null)
        {
            throw new EntityNotFoundException("User", id);
        }

        // Se email foi alterado, verificar se já existe
        if (!string.IsNullOrEmpty(user.Email) && user.Email != existingUser.Email)
        {
            var userWithEmail = await _userRepository.GetByEmailAsync(user.Email, cancellationToken);
            if (userWithEmail != null)
            {
                throw new ApiException(
                    $"Um usuário com o email '{user.Email}' já existe",
                    "USER_EMAIL_ALREADY_EXISTS",
                    $"Email: {user.Email}");
            }
        }

        // Se TaxId foi alterado, verificar se já existe
        if (!string.IsNullOrEmpty(user.TaxId) && user.TaxId != existingUser.TaxId)
        {
            var userWithTaxId = await _userRepository.GetByTaxIdAsync(user.TaxId, cancellationToken);
            if (userWithTaxId != null)
            {
                throw new ApiException(
                    $"Um usuário com o CPF/CNPJ '{user.TaxId}' já existe",
                    "USER_TAX_ID_ALREADY_EXISTS",
                    $"TaxId: {user.TaxId}");
            }
        }

        existingUser.Name = user.Name ?? existingUser.Name;
        existingUser.Email = user.Email ?? existingUser.Email;
        existingUser.TaxId = user.TaxId ?? existingUser.TaxId;
        existingUser.PhoneNumber = user.PhoneNumber ?? existingUser.PhoneNumber;
        existingUser.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(existingUser, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return existingUser;
    }

    public async Task DeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException("User", id);
        }

        await _userRepository.DeleteAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetUserWithDebitsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetWithDebitsAsync(id, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException("User", id);
        }

        return user;
    }
}

