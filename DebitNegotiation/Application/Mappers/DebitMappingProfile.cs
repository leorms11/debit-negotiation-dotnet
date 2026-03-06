using AutoMapper;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;
using DebitNegotiation.Application.DTOs.Debit;

namespace DebitNegotiation.Application.Mappers;

/// <summary>
/// Perfil de mapeamento para Debit
/// </summary>
public class DebitMappingProfile : Profile
{
    public DebitMappingProfile()
    {
        // CreateDebitDto -> Debit
        CreateMap<CreateDebitDto, Debit>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => DebitStatus.PENDING))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // Debit -> GetDebitDto
        CreateMap<Debit, GetDebitDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        // UpdateDebitDto -> Debit
        CreateMap<UpdateDebitDto, Debit>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}

