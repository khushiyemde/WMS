using Microsoft.EntityFrameworkCore;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;
using WMS.Infrastructure.Data;

namespace WMS.Infrastructure.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(WMSDbContext context) : base(context) { }

        // ── Projects ────────────────────────────────────────────────────────
        public override async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Client)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.Client)
                .Where(p => p.Status == "Active")
                .ToListAsync();
        }

        public async Task<Project?> UpdateProjectAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
            return project;
        }

        // ── Allocations ─────────────────────────────────────────────────────

        /// <summary>Only ACTIVE allocations for a project.</summary>
        public async Task<IEnumerable<EmployeeProject>> GetAssignedEmployeesAsync(int projectId)
        {
            return await _context.EmployeeProjects
                .Include(ep => ep.Employee).ThenInclude(e => e.Department)
                .Where(ep => ep.ProjectId == projectId && ep.Status == true)
                .OrderByDescending(ep => ep.AssignedOn)
                .ToListAsync();
        }

        /// <summary>Full history (active + inactive) for a project.</summary>
        public async Task<IEnumerable<EmployeeProject>> GetAllocationHistoryAsync(int projectId)
        {
            return await _context.EmployeeProjects
                .Include(ep => ep.Employee).ThenInclude(e => e.Department)
                .Include(ep => ep.Project)
                .Where(ep => ep.ProjectId == projectId)
                .OrderByDescending(ep => ep.AssignedOn)
                .ToListAsync();
        }

        /// <summary>Full allocation history for one employee across all projects.</summary>
        public async Task<IEnumerable<EmployeeProject>> GetAllocationHistoryByEmployeeAsync(int empId)
        {
            return await _context.EmployeeProjects
                .Include(ep => ep.Employee).ThenInclude(e => e.Department)
                .Include(ep => ep.Project)
                .Where(ep => ep.EmpId == empId)
                .OrderByDescending(ep => ep.AssignedOn)
                .ToListAsync();
        }

        public async Task<EmployeeProject?> GetAllocationByIdAsync(int allocationId)
        {
            return await _context.EmployeeProjects
                .Include(ep => ep.Employee).ThenInclude(e => e.Department)
                .Include(ep => ep.Project)
                .FirstOrDefaultAsync(ep => ep.AllocationId == allocationId);
        }

        /// <summary>Returns true if the employee already has an ACTIVE allocation on this project.</summary>
        public async Task<bool> IsEmployeeAlreadyAssignedAsync(int empId, int projectId)
        {
            return await _context.EmployeeProjects
                .AnyAsync(ep => ep.EmpId == empId && ep.ProjectId == projectId && ep.Status == true);
        }

        public async Task<EmployeeProject> AddAllocationAsync(EmployeeProject allocation)
        {
            await _context.EmployeeProjects.AddAsync(allocation);
            await _context.SaveChangesAsync();
            return allocation;
        }

        public async Task<EmployeeProject> UpdateAllocationAsync(EmployeeProject allocation)
        {
            _context.EmployeeProjects.Update(allocation);
            await _context.SaveChangesAsync();
            return allocation;
        }
    }
}
