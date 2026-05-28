using WMS.Application.DTOs;

namespace WMS.Application.Services.Interfaces
{
    public interface IProjectService
    {
        // Projects
        Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync();
        Task<ProjectDTO?>             GetProjectByIdAsync(int id);
        Task<ProjectDTO>              CreateProjectAsync(CreateProjectDTO dto);
        Task<ProjectDTO?>             UpdateProjectAsync(UpdateProjectDTO dto);
        Task<bool>                    DeleteProjectAsync(int id);

        // Allocations
        Task<AssignedEmployeeDTO>           AssignEmployeeAsync(AssignEmployeeDTO dto, string assignedBy, int assignedByUserId);
        Task<AssignedEmployeeDTO>           RemoveEmployeeAsync(int allocationId, string removedBy, int removedByUserId);
        Task<IEnumerable<AssignedEmployeeDTO>>  GetAssignedEmployeesAsync(int projectId);
        Task<IEnumerable<AllocationHistoryDTO>> GetAllocationHistoryAsync(int projectId);
        Task<IEnumerable<AllocationHistoryDTO>> GetAllocationHistoryByEmployeeAsync(int empId);
    }
}
