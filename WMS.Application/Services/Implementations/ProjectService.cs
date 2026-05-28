using AutoMapper;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;

namespace WMS.Application.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IAuditLogService   _auditLogService;
        private readonly IMapper            _mapper;

        public ProjectService(
            IProjectRepository projectRepository,
            IAuditLogService   auditLogService,
            IMapper            mapper)
        {
            _projectRepository = projectRepository;
            _auditLogService   = auditLogService;
            _mapper            = mapper;
        }

        // ── Projects ────────────────────────────────────────────────────────

        public async Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync()
        {
            var projects = await _projectRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProjectDTO>>(projects);
        }

        public async Task<ProjectDTO?> GetProjectByIdAsync(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            return project == null ? null : _mapper.Map<ProjectDTO>(project);
        }

        public async Task<ProjectDTO> CreateProjectAsync(CreateProjectDTO dto)
        {
            var project  = _mapper.Map<Project>(dto);
            project.Status = "Active";
            var created  = await _projectRepository.AddAsync(project);
            return _mapper.Map<ProjectDTO>(created);
        }

        public async Task<ProjectDTO?> UpdateProjectAsync(UpdateProjectDTO dto)
        {
            var project = await _projectRepository.GetByIdAsync(dto.ProjectId);
            if (project == null) return null;

            project.ProjectName = dto.ProjectName;
            project.ClientId    = dto.ClientId;
            project.StartDate   = dto.StartDate;
            project.EndDate     = dto.EndDate;
            project.Status      = dto.Status ?? project.Status;

            var updated = await _projectRepository.UpdateProjectAsync(project);
            return _mapper.Map<ProjectDTO>(updated);
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            return await _projectRepository.DeleteAsync(id);
        }

        // ── Allocations ─────────────────────────────────────────────────────

        public async Task<AssignedEmployeeDTO> AssignEmployeeAsync(
            AssignEmployeeDTO dto, string assignedBy, int assignedByUserId)
        {
            // Prevent duplicate active allocation
            bool alreadyAssigned = await _projectRepository
                .IsEmployeeAlreadyAssignedAsync(dto.EmpId, dto.ProjectId);
            if (alreadyAssigned)
                throw new Exception(
                    $"Employee {dto.EmpId} is already actively assigned to project {dto.ProjectId}.");

            var allocation = new EmployeeProject
            {
                EmpId       = dto.EmpId,
                ProjectId   = dto.ProjectId,
                AssignedOn  = DateTime.Now,
                CreateDate  = DateTime.Now,
                CreatedBy   = assignedBy,
                Status      = true
            };

            var created = await _projectRepository.AddAllocationAsync(allocation);

            // Audit
            await _auditLogService.LogAsync(
                "ProjectAllocation", created.AllocationId, "Assign", assignedByUserId);

            // Reload with nav props
            var full = await _projectRepository.GetAllocationByIdAsync(created.AllocationId);
            return MapToAssignedEmployeeDTO(full!);
        }

        public async Task<AssignedEmployeeDTO> RemoveEmployeeAsync(
            int allocationId, string removedBy, int removedByUserId)
        {
            var allocation = await _projectRepository.GetAllocationByIdAsync(allocationId);
            if (allocation == null)
                throw new Exception($"Allocation {allocationId} not found.");
            if (!allocation.Status)
                throw new Exception($"Allocation {allocationId} is already inactive.");

            // Soft-delete: mark inactive, record who removed and when
            allocation.Status      = false;
            allocation.UpdatedBy   = removedBy;
            allocation.UpdatedDate = DateTime.Now;

            var updated = await _projectRepository.UpdateAllocationAsync(allocation);

            // Audit
            await _auditLogService.LogAsync(
                "ProjectAllocation", allocationId, "Remove", removedByUserId);

            return MapToAssignedEmployeeDTO(updated);
        }

        public async Task<IEnumerable<AssignedEmployeeDTO>> GetAssignedEmployeesAsync(int projectId)
        {
            var list = await _projectRepository.GetAssignedEmployeesAsync(projectId);
            return list.Select(MapToAssignedEmployeeDTO);
        }

        public async Task<IEnumerable<AllocationHistoryDTO>> GetAllocationHistoryAsync(int projectId)
        {
            var list = await _projectRepository.GetAllocationHistoryAsync(projectId);
            return list.Select(MapToHistoryDTO);
        }

        public async Task<IEnumerable<AllocationHistoryDTO>> GetAllocationHistoryByEmployeeAsync(int empId)
        {
            var list = await _projectRepository.GetAllocationHistoryByEmployeeAsync(empId);
            return list.Select(MapToHistoryDTO);
        }

        // ── Mappers ─────────────────────────────────────────────────────────

        private static AssignedEmployeeDTO MapToAssignedEmployeeDTO(EmployeeProject ep) => new()
        {
            AllocationId = ep.AllocationId,
            EmpId        = ep.EmpId,
            EmployeeName = ep.Employee != null
                ? $"{ep.Employee.FirstName} {ep.Employee.LastName}" : $"Emp #{ep.EmpId}",
            Department   = ep.Employee?.Department?.DepartmentName ?? "-",
            AssignedOn   = ep.AssignedOn,
            AssignedBy   = ep.CreatedBy,
            IsActive     = ep.Status,
            RemovedBy    = ep.UpdatedBy,
            RemovedOn    = ep.UpdatedDate
        };

        private static AllocationHistoryDTO MapToHistoryDTO(EmployeeProject ep) => new()
        {
            AllocationId = ep.AllocationId,
            ProjectId    = ep.ProjectId,
            ProjectName  = ep.Project?.ProjectName ?? $"Project #{ep.ProjectId}",
            EmpId        = ep.EmpId,
            EmployeeName = ep.Employee != null
                ? $"{ep.Employee.FirstName} {ep.Employee.LastName}" : $"Emp #{ep.EmpId}",
            Department   = ep.Employee?.Department?.DepartmentName ?? "-",
            AssignedOn   = ep.AssignedOn,
            AssignedBy   = ep.CreatedBy,
            IsActive     = ep.Status,
            RemovedBy    = ep.UpdatedBy,
            RemovedOn    = ep.UpdatedDate,
            CreatedDate  = ep.CreateDate,
            UpdatedBy    = ep.UpdatedBy,
            UpdatedDate  = ep.UpdatedDate
        };
    }
}
