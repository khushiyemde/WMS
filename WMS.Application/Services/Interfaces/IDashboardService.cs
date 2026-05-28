using WMS.Application.DTOs;

namespace WMS.Application.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatsDTO>                    GetStatsAsync();
        Task<IEnumerable<AttendanceChartDTO>>      GetAttendanceChartAsync(int days = 7);
        Task<LeaveSummaryDTO>                      GetLeaveSummaryAsync();
        Task<IEnumerable<DepartmentHeadcountDTO>>  GetDepartmentHeadcountAsync();
        Task<IEnumerable<MonthlyAttendanceTrendDTO>> GetMonthlyTrendAsync(int months = 6);
        Task<IEnumerable<RecentActivityDTO>>       GetRecentActivityAsync(int count = 10);
    }
}
