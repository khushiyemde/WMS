using WMS.Domain.Entities;

namespace WMS.Domain.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>>         GetActiveProjectsAsync();
        Task<IEnumerable<EmployeeProject>> GetAssignedEmployeesAsync(int projectId);
        Task<IEnumerable<EmployeeProject>> GetAllocationHistoryAsync(int projectId);
        Task<IEnumerable<EmployeeProject>> GetAllocationHistoryByEmployeeAsync(int empId);
        Task<EmployeeProject?>             GetAllocationByIdAsync(int allocationId);
        Task<bool>                         IsEmployeeAlreadyAssignedAsync(int empId, int projectId);
        Task<EmployeeProject>              AddAllocationAsync(EmployeeProject allocation);
        Task<EmployeeProject>              UpdateAllocationAsync(EmployeeProject allocation);
        Task<Project?>                     UpdateProjectAsync(Project project);
    }
}
