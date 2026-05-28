using WMS.Application.DTOs;

namespace WMS.Application.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceDTO>                          CheckInAsync(CheckInDTO dto);
        Task<AttendanceDTO>                          CheckOutAsync(CheckOutDTO dto);
        Task<IEnumerable<AttendanceDTO>>             GetByEmployeeIdAsync(int empId);
        Task<AttendanceDTO>                          GetTodayAttendanceAsync(int empId);
        Task<MonthlyTimesheetDTO>                    GetMonthlyTimesheetAsync(int empId, int month, int year);
        Task<IEnumerable<TimesheetSummaryDTO>>       GetAllEmployeesTimesheetAsync(int month, int year);
        Task<IEnumerable<AttendanceDTO>>             GetByDateRangeAsync(int empId, DateTime from, DateTime to);
        Task<IEnumerable<DepartmentAttendanceSummaryDTO>> GetDepartmentSummaryAsync();
    }
}
