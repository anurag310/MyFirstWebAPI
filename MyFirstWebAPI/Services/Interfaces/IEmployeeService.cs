using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Services.Interfaces
{
    public interface IEmployeeService
    {

        Task<IEnumerable<EmployeeResponseDto>> GetAllAsync();

        Task<EmployeeResponseDto?> GetByIdAsync(int id);

        Task<EmployeeResponseDto> CreateAsync(EmployeeCreateDto dto);

        Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
