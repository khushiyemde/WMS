using System.Collections.Generic;
using System.Threading.Tasks;
using WMS.Application.DTOs;

namespace WMS.Application.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync();
        Task<EmployeeDTO> GetEmployeeByIdAsync(int id);
        Task<EmployeeDTO> CreateEmployeeAsync(CreateEmployeeDTO dto, int createdBy = 0);
        Task<EmployeeDTO> UpdateEmployeeAsync(UpdateEmployeeDTO dto, int updatedBy = 0);
        Task<bool> DeleteEmployeeAsync(int id, int deletedBy = 0);
        Task<IEnumerable<EmployeeDTO>> GetByDepartmentAsync(int departmentId);
    }
}