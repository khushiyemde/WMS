using Microsoft.EntityFrameworkCore;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;
using WMS.Infrastructure.Data;

namespace WMS.Infrastructure.Repositories
{
    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(WMSDbContext context) : base(context) { }

        public override async Task<IEnumerable<Attendance>> GetAllAsync() =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(int empId) =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a => a.EmpId == empId)
                .OrderByDescending(a => a.AttendanceDate)
                .ToListAsync();

        public async Task<Attendance> GetTodayAttendanceAsync(int empId) =>
            await _context.Attendances
                .FirstOrDefaultAsync(a =>
                    a.EmpId == empId &&
                    a.AttendanceDate.Date == DateTime.Today);

        public async Task<IEnumerable<Attendance>> GetMonthlyAsync(int empId, int month, int year) =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a =>
                    a.EmpId == empId &&
                    a.AttendanceDate.Month == month &&
                    a.AttendanceDate.Year  == year)
                .OrderBy(a => a.AttendanceDate)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetMonthlyAllEmployeesAsync(int month, int year) =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a =>
                    a.AttendanceDate.Month == month &&
                    a.AttendanceDate.Year  == year)
                .OrderBy(a => a.EmpId)
                .ThenBy(a => a.AttendanceDate)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetByDateRangeAsync(int empId, DateTime from, DateTime to) =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a =>
                    a.EmpId == empId &&
                    a.AttendanceDate.Date >= from.Date &&
                    a.AttendanceDate.Date <= to.Date)
                .OrderBy(a => a.AttendanceDate)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetTodayAllAsync() =>
            await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a => a.AttendanceDate.Date == DateTime.Today)
                .ToListAsync();
    }
}
