using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>KPI cards — total employees, leaves, attendance, projects</summary>
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats() =>
            Ok(await _dashboardService.GetStatsAsync());

        /// <summary>Attendance chart data for last N days (default 7)</summary>
        [HttpGet("attendance-chart")]
        public async Task<IActionResult> GetAttendanceChart([FromQuery] int days = 7) =>
            Ok(await _dashboardService.GetAttendanceChartAsync(days));

        /// <summary>Leave summary — pending, approved, rejected, by type</summary>
        [HttpGet("leave-summary")]
        public async Task<IActionResult> GetLeaveSummary() =>
            Ok(await _dashboardService.GetLeaveSummaryAsync());

        /// <summary>Employee count per department</summary>
        [HttpGet("department-headcount")]
        public async Task<IActionResult> GetDepartmentHeadcount() =>
            Ok(await _dashboardService.GetDepartmentHeadcountAsync());

        /// <summary>Monthly attendance trend for last N months (default 6)</summary>
        [HttpGet("monthly-trend")]
        public async Task<IActionResult> GetMonthlyTrend([FromQuery] int months = 6) =>
            Ok(await _dashboardService.GetMonthlyTrendAsync(months));

        /// <summary>Recent audit log activity (default last 10 actions)</summary>
        [HttpGet("recent-activity")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetRecentActivity([FromQuery] int count = 10) =>
            Ok(await _dashboardService.GetRecentActivityAsync(count));
    }
}
