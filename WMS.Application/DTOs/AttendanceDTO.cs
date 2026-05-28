using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace WMS.Application.DTOs
{
    // -- Existing DTOs (unchanged) -----------------------------
    public class AttendanceDTO
    {
        public int       AttendanceId   { get; set; }
        public int       EmpId          { get; set; }
        public string?   EmployeeName   { get; set; }
        public DateTime  CheckIn        { get; set; }
        public DateTime? CheckOut       { get; set; }
        public double?   TotalHours     { get; set; }
        public string?   WorkMode       { get; set; }
        public DateTime  AttendanceDate { get; set; }
    }

    public class CheckInDTO
    {
        [Required]
        public int EmpId { get; set; }

        [Required]
        [SwaggerSchema(Description = "Allowed values: WFO, WFH, Hybrid")]
        public string WorkMode { get; set; } = string.Empty;
    }

    public class CheckOutDTO
    {
        [Required]
        public int EmpId { get; set; }
    }

    // -- Monthly Timesheet -------------------------------------
    public class MonthlyTimesheetDTO
    {
        public int     EmpId          { get; set; }
        public string? EmployeeName   { get; set; }
        public string? Department     { get; set; }
        public int     Month          { get; set; }
        public int     Year           { get; set; }
        public string  MonthName      { get; set; } = string.Empty;

        public int     TotalWorkingDays   { get; set; }
        public int     PresentDays        { get; set; }
        public int     AbsentDays         { get; set; }
        public int     WFODays            { get; set; }
        public int     WFHDays            { get; set; }
        public int     HybridDays         { get; set; }

        public double  TotalHoursWorked   { get; set; }
        public double  AverageHoursPerDay { get; set; }
        public double  OvertimeHours      { get; set; }

        public List<AttendanceDTO> DailyRecords { get; set; } = new();
    }

    // -- Timesheet Summary (for all employees) -----------------
    public class TimesheetSummaryDTO
    {
        public int     EmpId          { get; set; }
        public string? EmployeeName   { get; set; }
        public string? Department     { get; set; }
        public int     PresentDays    { get; set; }
        public int     AbsentDays     { get; set; }
        public double  TotalHours     { get; set; }
        public double  AverageHours   { get; set; }
        public double  OvertimeHours  { get; set; }
        public string  Status         { get; set; } = string.Empty;
    }

    // -- Department Attendance Summary -------------------------
    public class DepartmentAttendanceSummaryDTO
    {
        public string DepartmentName  { get; set; } = string.Empty;
        public int    TotalEmployees  { get; set; }
        public int    PresentToday    { get; set; }
        public int    AbsentToday     { get; set; }
        public double AttendanceRate  { get; set; }
    }
}
