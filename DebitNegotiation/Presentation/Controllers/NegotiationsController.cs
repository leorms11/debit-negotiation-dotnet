using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Application.DTOs.Negotiation;
using DebitNegotiation.Presentation.Responses;
using DebitNegotiation.Common.Exceptions;
using CustomValidationException = DebitNegotiation.Common.Exceptions.ValidationException;

namespace DebitNegotiation.Presentation.Controllers;

/// <summary>
/// Controller para gerenciar operações com negociações
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class NegotiationsController : ControllerBase
{
    private readonly INegotiationService _negotiationService;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateNegotiationDto> _createValidator;
    private readonly ILogger<NegotiationsController> _logger;

    public NegotiationsController(
        INegotiationService negotiationService,
        IMapper mapper,
        IValidator<CreateNegotiationDto> createValidator,
        ILogger<NegotiationsController> logger)
    {
        _negotiationService = negotiationService;
        _mapper = mapper;
        _createValidator = createValidator;
        _logger = logger;
    }

    /// <summary>
    /// Criar uma nova negociação para um débito
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GetNegotiationDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetNegotiationDto>>> CreateNegotiation(
        [FromBody] CreateNegotiationDto createNegotiationDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando nova negociação para débito: {DebitId}", createNegotiationDto.DebitId);

        // Validar
        var validationResult = await _createValidator.ValidateAsync(createNegotiationDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new CustomValidationException("Validation failed", errors);
        }

        // Mapear e criar
        var negotiation = _mapper.Map<NegotiationSession>(createNegotiationDto);
        var createdNegotiation = await _negotiationService.CreateNegotiationAsync(negotiation, cancellationToken);

        // Mapear para DTO
        var negotiationDto = _mapper.Map<GetNegotiationDto>(createdNegotiation);

        var response = new ApiResponse<GetNegotiationDto>(negotiationDto, HttpContext.TraceIdentifier);
        return CreatedAtAction(nameof(GetNegotiation), new { id = createdNegotiation.Id }, response);
    }

    /// <summary>
    /// Obter uma negociação por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetNegotiationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetNegotiationDto>>> GetNegotiation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo negociação: {NegotiationId}", id);

        var negotiation = await _negotiationService.GetNegotiationAsync(id, cancellationToken);
        var negotiationDto = _mapper.Map<GetNegotiationDto>(negotiation);

        var response = new ApiResponse<GetNegotiationDto>(negotiationDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Listar todas as negociações
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetNegotiationDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GetNegotiationDto>>>> GetAllNegotiations(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Listando todas as negociações");

        var negotiations = await _negotiationService.GetAllNegotiationsAsync(cancellationToken);
        var negotiationDtos = _mapper.Map<IEnumerable<GetNegotiationDto>>(negotiations);

        var response = new ApiResponse<IEnumerable<GetNegotiationDto>>(negotiationDtos, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Obter negociações de um débito específico
    /// </summary>
    [HttpGet("debit/{debitId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetNegotiationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GetNegotiationDto>>>> GetNegotiationsByDebit(
        [FromRoute] Guid debitId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo negociações do débito: {DebitId}", debitId);

        var negotiations = await _negotiationService.GetNegotiationsByDebitAsync(debitId, cancellationToken);
        var negotiationDtos = _mapper.Map<IEnumerable<GetNegotiationDto>>(negotiations);

        var response = new ApiResponse<IEnumerable<GetNegotiationDto>>(negotiationDtos, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Atualizar uma negociação existente
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GetNegotiationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetNegotiationDto>>> UpdateNegotiation(
        [FromRoute] Guid id,
        [FromBody] UpdateNegotiationDto updateNegotiationDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Atualizando negociação: {NegotiationId}", id);

        // Mapear e atualizar
        var negotiation = _mapper.Map<NegotiationSession>(updateNegotiationDto);
        var updatedNegotiation = await _negotiationService.UpdateNegotiationAsync(id, negotiation, cancellationToken);

        // Mapear para DTO
        var negotiationDto = _mapper.Map<GetNegotiationDto>(updatedNegotiation);

        var response = new ApiResponse<GetNegotiationDto>(negotiationDto, HttpContext.TraceIdentifier);
        return Ok(response);
    }

    /// <summary>
    /// Deletar uma negociação
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> DeleteNegotiation(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deletando negociação: {NegotiationId}", id);

        await _negotiationService.DeleteNegotiationAsync(id, cancellationToken);

        var response = new ApiResponse(HttpContext.TraceIdentifier);
        return Ok(response);
    }
}

