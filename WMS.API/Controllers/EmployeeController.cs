using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(
            IEmployeeService employeeService,
            IEmployeeRepository employeeRepository)
        {
            _employeeService = employeeService;
            _employeeRepository = employeeRepository;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _employeeService.GetAllEmployeesAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var e = await _employeeService.GetEmployeeByIdAsync(id);
            return e == null ? NotFound(new { message = "Employee not found" }) : Ok(e);
        }

        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetByDepartment(int departmentId) =>
            Ok(await _employeeService.GetByDepartmentAsync(departmentId));

        [HttpGet("{id}/projects")]
        public async Task<IActionResult> GetMyProjects(int id)
        {
            var projects = await _employeeRepository.GetEmployeeProjectsAsync(id);
            return Ok(projects.Select(ep => new
            {
                projectId = ep.ProjectId,
                projectName = ep.Project.ProjectName,
                status = ep.Project.Status,
                assignedOn = ep.AssignedOn,
                startDate = ep.Project.StartDate,
                endDate = ep.Project.EndDate
            }));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var e = await _employeeService.CreateEmployeeAsync(dto, GetUserId());
                return CreatedAtAction(nameof(GetById), new { id = e.EmployeeId }, e);
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDTO dto)
        {
            dto.EmployeeId = id; // sync route id BEFORE validation
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                return Ok(await _employeeService.UpdateEmployeeAsync(dto, GetUserId()));
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id, GetUserId());
            return result
                ? Ok(new { message = "Employee deleted successfully" })
                : NotFound(new { message = "Employee not found" });
        }
    }
}