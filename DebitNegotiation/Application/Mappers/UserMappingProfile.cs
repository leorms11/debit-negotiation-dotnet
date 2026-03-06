using AutoMapper;

namespace DebitNegotiation.Application.Mappers;

/// <summary>
/// Perfil de mapeamento para User
/// </summary>
public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        // CreateUserDto -> User
        CreateMap<CreateUserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // User -> GetUserDto
        CreateMap<User, GetUserDto>();

        // UpdateUserDto -> User
        CreateMap<UpdateUserDto, User>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}

