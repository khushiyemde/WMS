namespace WMS.Application.Services.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> GenerateAttendanceReportAsync(int? empId, DateTime? from, DateTime? to);
        Task<byte[]> GenerateLeaveReportAsync(int? empId, DateTime? from, DateTime? to);
        Task<byte[]> GenerateEmployeeReportAsync(int? departmentId);
    }
}