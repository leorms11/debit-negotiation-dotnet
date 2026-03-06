using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Application.DTOs.Debit;
using DebitNegotiation.Presentation.Responses;
using DebitNegotiation.Common.Exceptions;
using CustomValidationException = DebitNegotiation.Common.Exceptions.ValidationException;

namespace DebitNegotiation.Presentation.Controllers;

/// <summary>
/// Controller para gerenciar operações com débitos
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class DebitsController : ControllerBase
{
    private readonly IDebitService _debitService;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateDebitDto> _createValidator;
    private readonly ILogger<DebitsController> _logger;

    public DebitsController(
        IDebitService debitService,
        IMapper mapper,
        IValidator<CreateDebitDto> createValidator,
        ILogger<DebitsController> logger)
    {
        _debitService = debitService;
        _mapper = mapper;
        _createValidator = createValidator;
        _logger = logger;
    }

    /// <summary>
    /// Criar um novo débito
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GetDebitDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetDebitDto>>> CreateDebit(
        [FromBody] CreateDebitDto createDebitDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando novo débito para usuário: {UserId}", createDebitDto.UserId);

        // Validar
        var validationResult = await _createValidator.ValidateAsync(createDebitDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new CustomValidationException("Validation failed", errors);
        }

        // Mapear e criar
        var debit = _mapper.Map<Debit>(createDebitDto);
        var createdDebit = await _debitService.CreateDebitAsync(debit, cancellationToken);

        // Mapear para DTO
        var debitDto = _mapper.Map<GetDebitDto>(createdDebit);

        var response = new ApiResponse<GetDebitDto>(debitDto, HttpContext.TraceIdentifier);
        return CreatedAtAction(nameof(GetDebit), new { id = createdDebit.Id }, response);
    }

    /// <summary>
    /// Obter um débito por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetDebitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetDebitDto>>> GetDebit(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo débito: {DebitId}", id);

        var debit = await _debitService.GetDebitAsync(id, cancellationToken);
        var debitDto = _mapper.Map<GetDebitDto>(debit);

        var response = new ApiResponse<GetDebitDto>(debitDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Listar todos os débitos
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetDebitDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GetDebitDto>>>> GetAllDebits(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Listando todos os débitos");

        var debits = await _debitService.GetAllDebitsAsync(cancellationToken);
        var debitDtos = _mapper.Map<IEnumerable<GetDebitDto>>(debits);

        var response = new ApiResponse<IEnumerable<GetDebitDto>>(debitDtos, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Obter débitos de um usuário específico
    /// </summary>
    [HttpGet("user/{userId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetDebitDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GetDebitDto>>>> GetDebitsByUser(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo débitos do usuário: {UserId}", userId);

        var debits = await _debitService.GetDebitsByUserAsync(userId, cancellationToken);
        var debitDtos = _mapper.Map<IEnumerable<GetDebitDto>>(debits);

        var response = new ApiResponse<IEnumerable<GetDebitDto>>(debitDtos, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Atualizar um débito existente
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetDebitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetDebitDto>>> UpdateDebit(
        [FromRoute] Guid id,
        [FromBody] UpdateDebitDto updateDebitDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Atualizando débito: {DebitId}", id);

        // Mapear e atualizar
        var debit = _mapper.Map<Debit>(updateDebitDto);
        var updatedDebit = await _debitService.UpdateDebitAsync(id, debit, cancellationToken);

        // Mapear para DTO
        var debitDto = _mapper.Map<GetDebitDto>(updatedDebit);

        var response = new ApiResponse<GetDebitDto>(debitDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Deletar um débito
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> DeleteDebit(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando débito: {DebitId}", id);

        await _debitService.DeleteDebitAsync(id, cancellationToken);

        var response = new ApiResponse(HttpContext.TraceIdentifier);
        return Ok(response);
    }
}

