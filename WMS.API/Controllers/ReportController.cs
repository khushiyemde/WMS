using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        public ReportController(IReportService reportService) { _reportService = reportService; }

        [HttpGet("attendance")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> AttendanceReport(
            [FromQuery] int? empId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var pdf = await _reportService.GenerateAttendanceReportAsync(empId, from, to);
            return File(pdf, "application/pdf", $"AttendanceReport_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpGet("leave")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> LeaveReport(
            [FromQuery] int? empId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var pdf = await _reportService.GenerateLeaveReportAsync(empId, from, to);
            return File(pdf, "application/pdf", $"LeaveReport_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpGet("employee")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> EmployeeReport([FromQuery] int? departmentId)
        {
            var pdf = await _reportService.GenerateEmployeeReportAsync(departmentId);
            return File(pdf, "application/pdf", $"EmployeeReport_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}