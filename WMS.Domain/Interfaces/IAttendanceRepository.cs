using WMS.Domain.Entities;

namespace WMS.Domain.Interfaces
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(int empId);
        Task<Attendance>              GetTodayAttendanceAsync(int empId);
        Task<IEnumerable<Attendance>> GetMonthlyAsync(int empId, int month, int year);
        Task<IEnumerable<Attendance>> GetMonthlyAllEmployeesAsync(int month, int year);
        Task<IEnumerable<Attendance>> GetByDateRangeAsync(int empId, DateTime from, DateTime to);
        Task<IEnumerable<Attendance>> GetTodayAllAsync();
    }
}
