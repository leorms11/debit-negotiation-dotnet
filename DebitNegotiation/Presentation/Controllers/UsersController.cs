using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Application.DTOs.User;
using DebitNegotiation.Presentation.Responses;
using DebitNegotiation.Common.Exceptions;
using CustomValidationException = DebitNegotiation.Common.Exceptions.ValidationException;

namespace DebitNegotiation.Presentation.Controllers;

/// <summary>
/// Controller para gerenciar operações com usuários
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<UpdateUserDto> _updateValidator;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUserService userService,
        IMapper mapper,
        IValidator<CreateUserDto> createValidator,
        IValidator<UpdateUserDto> updateValidator,
        ILogger<UsersController> logger)
    {
        _userService = userService;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    /// <summary>
    /// Criar um novo usuário
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<GetUserDto>>> CreateUser(
        [FromBody] CreateUserDto createUserDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando novo usuário: {Email}", createUserDto.Email);

        // Validar
        var validationResult = await _createValidator.ValidateAsync(createUserDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new CustomValidationException("Validation failed", errors);
        }

        // Mapear e criar
        var user = _mapper.Map<User>(createUserDto);
        var createdUser = await _userService.CreateUserAsync(user, cancellationToken);

        // Mapear para DTO
        var userDto = _mapper.Map<GetUserDto>(createdUser);

        var response = new ApiResponse<GetUserDto>(userDto, HttpContext.TraceIdentifier);
        return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, response);
    }

    /// <summary>
    /// Obter um usuário por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetUserDto>>> GetUser(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo usuário: {UserId}", id);

        var user = await _userService.GetUserAsync(id, cancellationToken);
        var userDto = _mapper.Map<GetUserDto>(user);

        var response = new ApiResponse<GetUserDto>(userDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Listar todos os usuários
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetUserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GetUserDto>>>> GetAllUsers(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Listando todos os usuários");

        var users = await _userService.GetAllUsersAsync(cancellationToken);
        var userDtos = _mapper.Map<IEnumerable<GetUserDto>>(users);

        var response = new ApiResponse<IEnumerable<GetUserDto>>(userDtos, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Atualizar um usuário existente
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetUserDto>>> UpdateUser(
        [FromRoute] Guid id,
        [FromBody] UpdateUserDto updateUserDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Atualizando usuário: {UserId}", id);

        // Validar
        var validationResult = await _updateValidator.ValidateAsync(updateUserDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new CustomValidationException("Validation failed", errors);
        }

        // Mapear e atualizar
        var user = _mapper.Map<User>(updateUserDto);
        var updatedUser = await _userService.UpdateUserAsync(id, user, cancellationToken);

        // Mapear para DTO
        var userDto = _mapper.Map<GetUserDto>(updatedUser);

        var response = new ApiResponse<GetUserDto>(userDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Deletar um usuário
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> DeleteUser(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando usuário: {UserId}", id);

        await _userService.DeleteUserAsync(id, cancellationToken);

        var response = new ApiResponse(HttpContext.TraceIdentifier);
        return Ok(response);
    }
}

