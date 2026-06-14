using AutoMapper;
using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Mapping
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            // DTO -> Entity
            CreateMap<EmployeeCreateDto, Employee>();

            CreateMap<EmployeeUpdateDto, Employee>();

            // Entity -> DTO
            CreateMap<Employee, EmployeeResponseDto>();

            CreateMap<Department, DepartmentDto>();

            CreateMap<Project, ProjectDto>();
        }
    }
}
