using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.Models;
using MyFirstWebAPI.Repositories.Interfaces;
using MyFirstWebAPI.Services.Interfaces;

namespace MyFirstWebAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;
        public EmployeeService(IEmployeeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
        {
            var employees =
                await _repository.GetAllAsync();

            return _mapper.Map<
                IEnumerable<EmployeeResponseDto>>
                (employees);
        }

        public async Task<EmployeeResponseDto?>
     GetByIdAsync(int id)
        {
            var employee =
                await _repository.GetByIdAsync(id);

            if (employee == null)
                return null;

            return _mapper.Map<EmployeeResponseDto>
                (employee);
        }

        public async Task<EmployeeResponseDto> CreateAsync(EmployeeCreateDto dto)
{
    var employee =
        _mapper.Map<Employee>(dto);

    await _repository.AddAsync(employee);

    return _mapper.Map<EmployeeResponseDto>(employee);
}

        public async Task<bool> UpdateAsync(
    int id,
    EmployeeUpdateDto dto)
        {
            var employee =
                await _repository.GetByIdAsync(id);

            if (employee == null)
                return false;

            _mapper.Map(dto, employee);

            await _repository.UpdateAsync(employee);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee =
                await _repository.GetByIdAsync(id);

            if (employee == null)
                return false;

            await _repository.DeleteAsync(employee);

            return true;
        }
    }
}
