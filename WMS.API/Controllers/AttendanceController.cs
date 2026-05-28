using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // -- Existing Endpoints --------------------------------

        [HttpPost("checkin")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInDTO dto)
        {
            var result = await _attendanceService.CheckInAsync(dto);
            return Ok(result);
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutDTO dto)
        {
            var result = await _attendanceService.CheckOutAsync(dto);
            return Ok(result);
        }

        [HttpGet("employee/{empId}")]
        public async Task<IActionResult> GetByEmployee(int empId) =>
            Ok(await _attendanceService.GetByEmployeeIdAsync(empId));

        [HttpGet("today/{empId}")]
        public async Task<IActionResult> GetToday(int empId) =>
            Ok(await _attendanceService.GetTodayAttendanceAsync(empId));

        // -- New Endpoints -------------------------------------

        /// <summary>Full monthly timesheet with daily records for one employee</summary>
        [HttpGet("timesheet/{empId}")]
        [SwaggerOperation(Summary = "Get monthly timesheet for an employee")]
        public async Task<IActionResult> GetMonthlyTimesheet(
            int empId,
            [FromQuery] int? month,
            [FromQuery] int? year)
        {
            var m = month ?? DateTime.Now.Month;
            var y = year  ?? DateTime.Now.Year;
            var result = await _attendanceService.GetMonthlyTimesheetAsync(empId, m, y);
            return Ok(result);
        }

        /// <summary>Monthly timesheet summary for ALL active employees</summary>
        [HttpGet("timesheet/all")]
        [Authorize(Roles = "Admin,Manager")]
        [SwaggerOperation(Summary = "Get monthly timesheet summary for all employees")]
        public async Task<IActionResult> GetAllTimesheets(
            [FromQuery] int? month,
            [FromQuery] int? year)
        {
            var m = month ?? DateTime.Now.Month;
            var y = year  ?? DateTime.Now.Year;
            var result = await _attendanceService.GetAllEmployeesTimesheetAsync(m, y);
            return Ok(result);
        }

        /// <summary>Attendance records between two dates for one employee</summary>
        [HttpGet("range/{empId}")]
        [SwaggerOperation(Summary = "Get attendance by date range")]
        public async Task<IActionResult> GetByDateRange(
            int empId,
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            var result = await _attendanceService.GetByDateRangeAsync(empId, from, to);
            return Ok(result);
        }

        /// <summary>Today attendance per department with attendance rate</summary>
        [HttpGet("department-summary")]
        [Authorize(Roles = "Admin,Manager")]
        [SwaggerOperation(Summary = "Get today attendance summary by department")]
        public async Task<IActionResult> GetDepartmentSummary() =>
            Ok(await _attendanceService.GetDepartmentSummaryAsync());
    }
}
