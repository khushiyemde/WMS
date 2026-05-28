namespace WMS.Application.DTOs
{
    public class AttendanceReportDTO
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public DateTime Date { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public double? TotalHours { get; set; }
        public string WorkMode { get; set; }
    }

    public class LeaveReportDTO
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string LeaveType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Status { get; set; }
        public DateTime AppliedOn { get; set; }
    }

    public class EmployeeReportDTO
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime DOJ { get; set; }
    }
}