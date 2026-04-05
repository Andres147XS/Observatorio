using AutoMapper;
using ObservatorioITM.API.DTOs.Request;
using ObservatorioITM.API.DTOs.Response;
using ObservatorioITM.Domain.Entities;

namespace ObservatorioITM.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<EventRequestDTO, AstronomyEvent>();

        CreateMap<AstronomyEvent, EventResponseDTO>().ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString())).ForMember(dest => dest.CreatedByUserName,
                opt => opt.MapFrom(src => src.CreatedBy != null ? src.CreatedBy.FullName : null)).ForMember(dest => dest.ReviewedByUserName,
                opt => opt.MapFrom(src => src.ReviewedBy != null ? src.ReviewedBy.FullName : null));

        CreateMap<UserRequestDTO, User>().ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); 

        CreateMap<User, UserResponseDTO>();

        CreateMap<AtmosphericConditionRequestDTO, AtmosphericCondition>().ForMember(dest => dest.IsFavorable, opt => opt.Ignore()); 

        CreateMap<AtmosphericCondition, AtmosphericConditionResponseDTO>();
    }
}