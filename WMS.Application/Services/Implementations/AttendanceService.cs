using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;
using WMS.Infrastructure.Data;

namespace WMS.Application.Services.Implementations
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly WMSDbContext          _context;
        private readonly IMapper               _mapper;

        private const double STANDARD_HOURS = 8.0;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            WMSDbContext context,
            IMapper mapper)
        {
            _attendanceRepository = attendanceRepository;
            _context              = context;
            _mapper               = mapper;
        }

        // -- Check In -----------------------------------------
        public async Task<AttendanceDTO> CheckInAsync(CheckInDTO dto)
        {
            var existing = await _attendanceRepository.GetTodayAttendanceAsync(dto.EmpId);
            if (existing != null && existing.CheckOut == null)
                throw new Exception($"Employee {dto.EmpId} has already checked in today and has not checked out yet.");
            if (existing != null && existing.CheckOut != null)
                throw new Exception($"Employee {dto.EmpId} has already completed attendance for today.");

            var created = await _attendanceRepository.AddAsync(new Attendance
            {
                EmpId          = dto.EmpId,
                CheckIn        = DateTime.Now,
                WorkMode       = dto.WorkMode,
                AttendanceDate = DateTime.Today
            });
            return _mapper.Map<AttendanceDTO>(created);
        }

        // -- Check Out ----------------------------------------
        public async Task<AttendanceDTO> CheckOutAsync(CheckOutDTO dto)
        {
            var attendance = await _attendanceRepository.GetTodayAttendanceAsync(dto.EmpId);
            if (attendance == null)
                throw new Exception($"Employee {dto.EmpId} has not checked in today. Cannot check out.");
            if (attendance.CheckOut != null)
                throw new Exception($"Employee {dto.EmpId} has already checked out today at {attendance.CheckOut}.");

            attendance.CheckOut   = DateTime.Now;
            attendance.TotalHours = (attendance.CheckOut.Value - attendance.CheckIn).TotalHours;
            return _mapper.Map<AttendanceDTO>(await _attendanceRepository.UpdateAsync(attendance));
        }

        // -- Get By Employee ----------------------------------
        public async Task<IEnumerable<AttendanceDTO>> GetByEmployeeIdAsync(int empId) =>
            _mapper.Map<IEnumerable<AttendanceDTO>>(
                await _attendanceRepository.GetByEmployeeIdAsync(empId));

        // -- Get Today ----------------------------------------
        public async Task<AttendanceDTO> GetTodayAttendanceAsync(int empId) =>
            _mapper.Map<AttendanceDTO>(
                await _attendanceRepository.GetTodayAttendanceAsync(empId));

        // -- Get By Date Range --------------------------------
        public async Task<IEnumerable<AttendanceDTO>> GetByDateRangeAsync(
            int empId, DateTime from, DateTime to) =>
            _mapper.Map<IEnumerable<AttendanceDTO>>(
                await _attendanceRepository.GetByDateRangeAsync(empId, from, to));

        // -- Monthly Timesheet for one employee ---------------
        public async Task<MonthlyTimesheetDTO> GetMonthlyTimesheetAsync(
            int empId, int month, int year)
        {
            var records = (await _attendanceRepository.GetMonthlyAsync(empId, month, year))
                          .ToList();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == empId);

            var workingDays   = GetWorkingDaysInMonth(month, year);
            var presentDays   = records.Count;
            var totalHours    = records.Where(r => r.TotalHours.HasValue)
                                       .Sum(r => r.TotalHours!.Value);
            var avgHours      = presentDays > 0
                                ? Math.Round(totalHours / presentDays, 2) : 0;
            var overtimeHours = records.Where(r => r.TotalHours.HasValue)
                                       .Sum(r => Math.Max(0, r.TotalHours!.Value - STANDARD_HOURS));

            return new MonthlyTimesheetDTO
            {
                EmpId             = empId,
                EmployeeName      = employee != null
                                    ? $"{employee.FirstName} {employee.LastName}" : $"Emp #{empId}",
                Department        = employee?.Department?.DepartmentName ?? "-",
                Month             = month,
                Year              = year,
                MonthName         = new DateTime(year, month, 1).ToString("MMMM yyyy"),
                TotalWorkingDays  = workingDays,
                PresentDays       = presentDays,
                AbsentDays        = Math.Max(0, workingDays - presentDays),
                WFODays           = records.Count(r => r.WorkMode == "WFO"),
                WFHDays           = records.Count(r => r.WorkMode == "WFH"),
                HybridDays        = records.Count(r => r.WorkMode == "Hybrid"),
                TotalHoursWorked  = Math.Round(totalHours, 2),
                AverageHoursPerDay = avgHours,
                OvertimeHours     = Math.Round(overtimeHours, 2),
                DailyRecords      = _mapper.Map<List<AttendanceDTO>>(records)
            };
        }

        // -- Monthly Timesheet Summary for ALL employees ------
        public async Task<IEnumerable<TimesheetSummaryDTO>> GetAllEmployeesTimesheetAsync(
            int month, int year)
        {
            var allRecords   = (await _attendanceRepository.GetMonthlyAllEmployeesAsync(month, year))
                               .ToList();
            var allEmployees = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.Status == "Active")
                .ToListAsync();
            var workingDays  = GetWorkingDaysInMonth(month, year);

            return allEmployees.Select(emp =>
            {
                var empRecords    = allRecords.Where(r => r.EmpId == emp.EmployeeId).ToList();
                var presentDays   = empRecords.Count;
                var totalHours    = empRecords.Where(r => r.TotalHours.HasValue)
                                             .Sum(r => r.TotalHours!.Value);
                var avgHours      = presentDays > 0
                                    ? Math.Round(totalHours / presentDays, 2) : 0;
                var overtimeHours = empRecords.Where(r => r.TotalHours.HasValue)
                                             .Sum(r => Math.Max(0, r.TotalHours!.Value - STANDARD_HOURS));
                var absentDays    = Math.Max(0, workingDays - presentDays);

                var status = presentDays == 0              ? "Absent"
                           : presentDays >= workingDays    ? "Full Attendance"
                           : absentDays  <= 2              ? "Good"
                                                           : "Needs Attention";

                return new TimesheetSummaryDTO
                {
                    EmpId         = emp.EmployeeId,
                    EmployeeName  = $"{emp.FirstName} {emp.LastName}",
                    Department    = emp.Department?.DepartmentName ?? "-",
                    PresentDays   = presentDays,
                    AbsentDays    = absentDays,
                    TotalHours    = Math.Round(totalHours, 2),
                    AverageHours  = avgHours,
                    OvertimeHours = Math.Round(overtimeHours, 2),
                    Status        = status
                };
            }).OrderBy(e => e.Department).ThenBy(e => e.EmployeeName);
        }

        // -- Department Attendance Summary (today) ------------
        public async Task<IEnumerable<DepartmentAttendanceSummaryDTO>> GetDepartmentSummaryAsync()
        {
            var todayRecords = (await _attendanceRepository.GetTodayAllAsync()).ToList();
            var departments  = await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

            return departments.Select(dept =>
            {
                var activeEmps  = dept.Employees.Count(e => e.Status == "Active");
                var presentToday = todayRecords.Count(r =>
                    r.Employee?.DepartmentId == dept.DepartmentId);
                var absentToday = Math.Max(0, activeEmps - presentToday);
                var rate        = activeEmps > 0
                                  ? Math.Round((double)presentToday / activeEmps * 100, 1) : 0;

                return new DepartmentAttendanceSummaryDTO
                {
                    DepartmentName = dept.DepartmentName,
                    TotalEmployees = activeEmps,
                    PresentToday   = presentToday,
                    AbsentToday    = absentToday,
                    AttendanceRate = rate
                };
            }).OrderByDescending(d => d.AttendanceRate);
        }

        // -- Helper: count working days (Mon-Fri) in a month --
        private static int GetWorkingDaysInMonth(int month, int year)
        {
            var daysInMonth = DateTime.DaysInMonth(year, month);
            int count = 0;
            for (int d = 1; d <= daysInMonth; d++)
            {
                var day = new DateTime(year, month, d).DayOfWeek;
                if (day != DayOfWeek.Saturday && day != DayOfWeek.Sunday)
                    count++;
            }
            return count;
        }
    }
}
