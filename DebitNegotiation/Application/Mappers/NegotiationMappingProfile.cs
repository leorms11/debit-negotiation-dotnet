using AutoMapper;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Application.DTOs.Negotiation;

namespace DebitNegotiation.Application.Mappers;

/// <summary>
/// Perfil de mapeamento para NegotiationSession
/// </summary>
public class NegotiationMappingProfile : Profile
{
    public NegotiationMappingProfile()
    {
        // CreateNegotiationDto -> NegotiationSession
        CreateMap<CreateNegotiationDto, NegotiationSession>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => NegotiationStatus.INITIATED))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // NegotiationSession -> GetNegotiationDto
        CreateMap<NegotiationSession, GetNegotiationDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        // UpdateNegotiationDto -> NegotiationSession
        CreateMap<UpdateNegotiationDto, NegotiationSession>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}

