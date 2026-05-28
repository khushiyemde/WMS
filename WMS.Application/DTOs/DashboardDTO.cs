namespace WMS.Application.DTOs
{
    // -- KPI Stats Card ----------------------------------------
    public class DashboardStatsDTO
    {
        public int TotalEmployees       { get; set; }
        public int ActiveEmployees      { get; set; }
        public int InactiveEmployees    { get; set; }
        public int TotalDepartments     { get; set; }
        public int TotalProjects        { get; set; }
        public int ActiveProjects       { get; set; }
        public int PendingLeaves        { get; set; }
        public int ApprovedLeavesToday  { get; set; }
        public int CheckedInToday       { get; set; }
        public int TotalAnnouncements   { get; set; }
    }

    // -- Attendance Chart --------------------------------------
    public class AttendanceChartDTO
    {
        public string Date          { get; set; }
        public int    Present       { get; set; }
        public int    Absent        { get; set; }
        public int    WFH           { get; set; }
        public int    WFO           { get; set; }
        public int    Hybrid        { get; set; }
    }

    // -- Leave Summary -----------------------------------------
    public class LeaveSummaryDTO
    {
        public int PendingLeaves    { get; set; }
        public int ApprovedLeaves   { get; set; }
        public int RejectedLeaves   { get; set; }
        public int CancelledLeaves  { get; set; }
        public List<LeaveTypeCountDTO> ByType { get; set; } = new();
    }

    public class LeaveTypeCountDTO
    {
        public string LeaveType { get; set; }
        public int    Count     { get; set; }
    }

    // -- Department Headcount ----------------------------------
    public class DepartmentHeadcountDTO
    {
        public string DepartmentName { get; set; }
        public int    EmployeeCount  { get; set; }
        public int    ActiveCount    { get; set; }
    }

    // -- Monthly Attendance Trend ------------------------------
    public class MonthlyAttendanceTrendDTO
    {
        public string Month           { get; set; }
        public int    TotalCheckIns   { get; set; }
        public double AvgHoursPerDay  { get; set; }
    }

    // -- Recent Activity ---------------------------------------
    public class RecentActivityDTO
    {
        public string EntityName { get; set; }
        public string Action     { get; set; }
        public int    RecordId   { get; set; }
        public int    CreatedBy  { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
