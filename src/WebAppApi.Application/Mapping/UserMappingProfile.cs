using AutoMapper;
using WebAppApi.Application.DTOs.Auth;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Application.Mapping;

public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserRegisterDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
    }
}
