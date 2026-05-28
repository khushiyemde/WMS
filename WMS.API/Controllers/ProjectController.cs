using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private int    GetUserId()   => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        private string GetUsername() => User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";

        // ── Projects ─────────────────────────────────────────────────────────

        /// <summary>Get all projects</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            return Ok(projects);
        }

        /// <summary>Get a project by ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound(new { message = "Project not found" });
            return Ok(project);
        }

        /// <summary>Create a new project (Admin / Manager)</summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateProjectDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var project = await _projectService.CreateProjectAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = project.ProjectId }, project);
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Update an existing project (Admin / Manager)</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                dto.ProjectId = id;
                var result = await _projectService.UpdateProjectAsync(dto);
                if (result == null) return NotFound(new { message = "Project not found" });
                return Ok(result);
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Delete a project (Admin only)</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _projectService.DeleteProjectAsync(id);
            if (!result) return NotFound(new { message = "Project not found" });
            return Ok(new { message = "Project deleted successfully" });
        }

        // ── Allocations ───────────────────────────────────────────────────────

        /// <summary>Assign an employee to a project (Admin / Manager)</summary>
        [HttpPost("assign")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> AssignEmployee([FromBody] AssignEmployeeDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var result = await _projectService.AssignEmployeeAsync(dto, GetUsername(), GetUserId());
                return Ok(new
                {
                    message    = "Employee assigned successfully",
                    allocation = result
                });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Remove (deactivate) an employee from a project (Admin / Manager)</summary>
        [HttpPut("remove/{allocationId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RemoveEmployee(int allocationId)
        {
            try
            {
                var result = await _projectService.RemoveEmployeeAsync(
                    allocationId, GetUsername(), GetUserId());
                return Ok(new
                {
                    message    = "Employee removed from project successfully",
                    allocation = result
                });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Get currently active employees on a project</summary>
        [HttpGet("{id}/employees")]
        public async Task<IActionResult> GetAssignedEmployees(int id)
        {
            var employees = await _projectService.GetAssignedEmployeesAsync(id);
            return Ok(employees);
        }

        /// <summary>Get full allocation history for a project (active + removed)</summary>
        [HttpGet("{id}/history")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllocationHistory(int id)
        {
            var history = await _projectService.GetAllocationHistoryAsync(id);
            return Ok(history);
        }

        /// <summary>Get full allocation history for a specific employee across all projects</summary>
        [HttpGet("employee/{empId}/history")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllocationHistoryByEmployee(int empId)
        {
            var history = await _projectService.GetAllocationHistoryByEmployeeAsync(empId);
            return Ok(history);
        }
    }
}
