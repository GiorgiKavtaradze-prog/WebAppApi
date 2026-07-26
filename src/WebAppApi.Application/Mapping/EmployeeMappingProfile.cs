using AutoMapper;
using WebAppApi.Application.DTOs.Employees;
using WebAppApi.Domain.Entities;

namespace WebAppApi.Application.Mapping;

public sealed class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DateOfBirth));

        CreateMap<EmployeeCreateDto, Employee>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.LastModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DOB))
            .ForMember(dest => dest.DepartmentId, opt => opt.Ignore())
            .ForMember(dest => dest.DepartmentEntity, opt => opt.Ignore());

        CreateMap<EmployeeUpdateDto, Employee>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.LastModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DOB))
            .ForMember(dest => dest.DepartmentId, opt => opt.Ignore())
            .ForMember(dest => dest.DepartmentEntity, opt => opt.Ignore());
    }
}
