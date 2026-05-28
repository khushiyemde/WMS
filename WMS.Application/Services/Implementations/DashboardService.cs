using Microsoft.EntityFrameworkCore;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Infrastructure.Data;

namespace WMS.Application.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly WMSDbContext _context;

        public DashboardService(WMSDbContext context)
        {
            _context = context;
        }

        // -- KPI Stats -----------------------------------------
        public async Task<DashboardStatsDTO> GetStatsAsync()
        {
            var today = DateTime.Today;

            var totalEmployees    = await _context.Employees.CountAsync();
            var activeEmployees   = await _context.Employees.CountAsync(e => e.Status == "Active");
            var totalDepartments  = await _context.Departments.CountAsync();
            var totalProjects     = await _context.Projects.CountAsync();
            var activeProjects    = await _context.Projects.CountAsync(p => p.Status == "Active");
            var pendingLeaves     = await _context.LeaveRequests.CountAsync(l => l.Status == "Pending");
            var approvedToday     = await _context.LeaveRequests.CountAsync(
                                        l => l.Status == "Approved" &&
                                        l.ApprovedOn.HasValue &&
                                        l.ApprovedOn.Value.Date == today);
            var checkedInToday    = await _context.Attendances.CountAsync(
                                        a => a.AttendanceDate.Date == today);
            var totalAnnouncements = await _context.Announcements.CountAsync(a => a.IsActive);

            return new DashboardStatsDTO
            {
                TotalEmployees      = totalEmployees,
                ActiveEmployees     = activeEmployees,
                InactiveEmployees   = totalEmployees - activeEmployees,
                TotalDepartments    = totalDepartments,
                TotalProjects       = totalProjects,
                ActiveProjects      = activeProjects,
                PendingLeaves       = pendingLeaves,
                ApprovedLeavesToday = approvedToday,
                CheckedInToday      = checkedInToday,
                TotalAnnouncements  = totalAnnouncements
            };
        }

        // -- Attendance Chart (last N days) --------------------
        public async Task<IEnumerable<AttendanceChartDTO>> GetAttendanceChartAsync(int days = 7)
        {
            var from = DateTime.Today.AddDays(-days + 1);

            var attendance = await _context.Attendances
                .Where(a => a.AttendanceDate.Date >= from)
                .ToListAsync();

            var totalEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");

            var result = new List<AttendanceChartDTO>();

            for (int i = 0; i < days; i++)
            {
                var date       = from.AddDays(i);
                var dayRecords = attendance.Where(a => a.AttendanceDate.Date == date).ToList();

                var present = dayRecords.Count;
                var wfh     = dayRecords.Count(a => a.WorkMode == "WFH");
                var wfo     = dayRecords.Count(a => a.WorkMode == "WFO");
                var hybrid  = dayRecords.Count(a => a.WorkMode == "Hybrid");
                var absent  = totalEmployees - present;

                result.Add(new AttendanceChartDTO
                {
                    Date    = date.ToString("dd MMM"),
                    Present = present,
                    Absent  = absent < 0 ? 0 : absent,
                    WFH     = wfh,
                    WFO     = wfo,
                    Hybrid  = hybrid
                });
            }

            return result;
        }

        // -- Leave Summary -------------------------------------
        public async Task<LeaveSummaryDTO> GetLeaveSummaryAsync()
        {
            var leaves = await _context.LeaveRequests.ToListAsync();

            var byType = leaves
                .GroupBy(l => l.LeaveType)
                .Select(g => new LeaveTypeCountDTO
                {
                    LeaveType = g.Key,
                    Count     = g.Count()
                })
                .ToList();

            return new LeaveSummaryDTO
            {
                PendingLeaves   = leaves.Count(l => l.Status == "Pending"),
                ApprovedLeaves  = leaves.Count(l => l.Status == "Approved"),
                RejectedLeaves  = leaves.Count(l => l.Status == "Rejected"),
                CancelledLeaves = leaves.Count(l => l.Status == "Cancelled"),
                ByType          = byType
            };
        }

        // -- Department Headcount ------------------------------
        public async Task<IEnumerable<DepartmentHeadcountDTO>> GetDepartmentHeadcountAsync()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

            return departments.Select(d => new DepartmentHeadcountDTO
            {
                DepartmentName = d.DepartmentName,
                EmployeeCount  = d.Employees.Count,
                ActiveCount    = d.Employees.Count(e => e.Status == "Active")
            }).OrderByDescending(d => d.EmployeeCount);
        }

        // -- Monthly Attendance Trend --------------------------
        public async Task<IEnumerable<MonthlyAttendanceTrendDTO>> GetMonthlyTrendAsync(int months = 6)
        {
            var from = DateTime.Today.AddMonths(-months + 1);
            from = new DateTime(from.Year, from.Month, 1);

            var attendance = await _context.Attendances
                .Where(a => a.AttendanceDate >= from)
                .ToListAsync();

            var result = new List<MonthlyAttendanceTrendDTO>();

            for (int i = 0; i < months; i++)
            {
                var monthStart = from.AddMonths(i);
                var monthEnd   = monthStart.AddMonths(1);

                var monthRecords = attendance
                    .Where(a => a.AttendanceDate >= monthStart && a.AttendanceDate < monthEnd)
                    .ToList();

                var avgHours = monthRecords.Any()
                    ? monthRecords.Where(a => a.TotalHours.HasValue)
                                  .Select(a => a.TotalHours!.Value)
                                  .DefaultIfEmpty(0)
                                  .Average()
                    : 0;

                result.Add(new MonthlyAttendanceTrendDTO
                {
                    Month          = monthStart.ToString("MMM yyyy"),
                    TotalCheckIns  = monthRecords.Count,
                    AvgHoursPerDay = Math.Round(avgHours, 2)
                });
            }

            return result;
        }

        // -- Recent Activity from Audit Log --------------------
        public async Task<IEnumerable<RecentActivityDTO>> GetRecentActivityAsync(int count = 10)
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(a => a.CreatedOn)
                .Take(count)
                .ToListAsync();

            return logs.Select(a => new RecentActivityDTO
            {
                EntityName = a.EntityName,
                Action     = a.Action,
                RecordId   = a.RecordId,
                CreatedBy  = a.CreatedBy,
                CreatedOn  = a.CreatedOn
            });
        }
    }
}
