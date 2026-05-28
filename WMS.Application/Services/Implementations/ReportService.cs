using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Interfaces;

namespace WMS.Application.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly ILeaveRepository _leaveRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ReportService(
            IAttendanceRepository attendanceRepository,
            ILeaveRepository leaveRepository,
            IEmployeeRepository employeeRepository)
        {
            _attendanceRepository = attendanceRepository;
            _leaveRepository = leaveRepository;
            _employeeRepository = employeeRepository;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> GenerateAttendanceReportAsync(int? empId, DateTime? from, DateTime? to)
        {
            var allAttendance = empId.HasValue
                ? await _attendanceRepository.GetByEmployeeIdAsync(empId.Value)
                : (await _attendanceRepository.GetAllAsync());

            var filtered = allAttendance
                .Where(a => (!from.HasValue || a.AttendanceDate >= from.Value)
                         && (!to.HasValue || a.AttendanceDate <= to.Value))
                .OrderBy(a => a.AttendanceDate)
                .ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Workforce Management System")
                            .FontSize(18).Bold().AlignCenter();
                        col.Item().Text("Attendance Report")
                            .FontSize(14).AlignCenter();
                        col.Item().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                            .FontSize(9).AlignCenter().FontColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2); // Employee
                            columns.RelativeColumn(2); // Department
                            columns.RelativeColumn(1.5f); // Date
                            columns.RelativeColumn(1.5f); // Check In
                            columns.RelativeColumn(1.5f); // Check Out
                            columns.RelativeColumn(1); // Hours
                            columns.RelativeColumn(1); // Mode
                        });

                        // Header row
                        static IContainer HeaderCell(IContainer c) =>
                            c.Background(Colors.Blue.Darken2).Padding(5);

                        table.Header(header =>
                        {
                            foreach (var h in new[] { "Employee", "Department", "Date", "Check In", "Check Out", "Hours", "Mode" })
                                header.Cell().Element(HeaderCell)
                                    .Text(h).FontColor(Colors.White).Bold().FontSize(9);
                        });

                        // Data rows
                        bool alt = false;
                        foreach (var a in filtered)
                        {
                            var bg = alt ? Colors.Grey.Lighten4 : Colors.White;
                            alt = !alt;

                            IContainer Cell(IContainer c) => c.Background(bg).BorderBottom(0.5f)
                                .BorderColor(Colors.Grey.Lighten2).Padding(5);

                            var empName = a.Employee != null
                                ? $"{a.Employee.FirstName} {a.Employee.LastName}" : $"Emp #{a.EmpId}";
                            var dept = a.Employee?.Department?.DepartmentName ?? "-";

                            table.Cell().Element(Cell).Text(empName);
                            table.Cell().Element(Cell).Text(dept);
                            table.Cell().Element(Cell).Text(a.AttendanceDate.ToString("dd MMM yyyy"));
                            table.Cell().Element(Cell).Text(a.CheckIn.ToString("HH:mm"));
                            table.Cell().Element(Cell).Text(a.CheckOut?.ToString("HH:mm") ?? "-");
                            table.Cell().Element(Cell).Text(a.TotalHours.HasValue ? $"{a.TotalHours:F1}h" : "-");
                            table.Cell().Element(Cell).Text(a.WorkMode ?? "-");
                        }
                    });

                    page.Footer().AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ").FontSize(9);
                            x.CurrentPageNumber().FontSize(9);
                            x.Span(" of ").FontSize(9);
                            x.TotalPages().FontSize(9);
                        });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> GenerateLeaveReportAsync(int? empId, DateTime? from, DateTime? to)
        {
            var allLeaves = empId.HasValue
                ? await _leaveRepository.GetByEmployeeIdAsync(empId.Value)
                : (await _leaveRepository.GetAllAsync());

            var filtered = allLeaves
                .Where(l => (!from.HasValue || l.FromDate >= from.Value)
                         && (!to.HasValue || l.ToDate <= to.Value))
                .OrderBy(l => l.AppliedOn)
                .ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Workforce Management System")
                            .FontSize(18).Bold().AlignCenter();
                        col.Item().Text("Leave Report")
                            .FontSize(14).AlignCenter();
                        col.Item().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                            .FontSize(9).AlignCenter().FontColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);   // Employee
                            columns.RelativeColumn(2);   // Department
                            columns.RelativeColumn(1.5f); // Leave Type
                            columns.RelativeColumn(1.5f); // From
                            columns.RelativeColumn(1.5f); // To
                            columns.RelativeColumn(1);   // Status
                            columns.RelativeColumn(1.5f); // Applied On
                        });

                        static IContainer HeaderCell(IContainer c) =>
                            c.Background(Colors.Green.Darken2).Padding(5);

                        table.Header(header =>
                        {
                            foreach (var h in new[] { "Employee", "Department", "Leave Type", "From", "To", "Status", "Applied On" })
                                header.Cell().Element(HeaderCell)
                                    .Text(h).FontColor(Colors.White).Bold().FontSize(9);
                        });

                        bool alt = false;
                        foreach (var l in filtered)
                        {
                            var bg = alt ? Colors.Grey.Lighten4 : Colors.White;
                            alt = !alt;

                            IContainer Cell(IContainer c) => c.Background(bg).BorderBottom(0.5f)
                                .BorderColor(Colors.Grey.Lighten2).Padding(5);

                            var statusColor = l.Status == "Approved" ? Colors.Green.Darken2
                                           : l.Status == "Rejected" ? Colors.Red.Darken2
                                           : Colors.Orange.Darken2;

                            var empName = l.Employee != null
                                ? $"{l.Employee.FirstName} {l.Employee.LastName}" : $"Emp #{l.EmpId}";
                            var dept = l.Employee?.Department?.DepartmentName ?? "-";

                            table.Cell().Element(Cell).Text(empName);
                            table.Cell().Element(Cell).Text(dept);
                            table.Cell().Element(Cell).Text(l.LeaveType);
                            table.Cell().Element(Cell).Text(l.FromDate.ToString("dd MMM yyyy"));
                            table.Cell().Element(Cell).Text(l.ToDate.ToString("dd MMM yyyy"));
                            table.Cell().Element(Cell).Text(l.Status).FontColor(statusColor).Bold();
                            table.Cell().Element(Cell).Text(l.AppliedOn.ToString("dd MMM yyyy"));
                        }
                    });

                    page.Footer().AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ").FontSize(9);
                            x.CurrentPageNumber().FontSize(9);
                            x.Span(" of ").FontSize(9);
                            x.TotalPages().FontSize(9);
                        });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> GenerateEmployeeReportAsync(int? departmentId)
        {
            var allEmployees = departmentId.HasValue
                ? await _employeeRepository.GetByDepartmentAsync(departmentId.Value)
                : await _employeeRepository.GetAllAsync();

            var employees = allEmployees.OrderBy(e => e.Department?.DepartmentName)
                                        .ThenBy(e => e.FirstName).ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Workforce Management System")
                            .FontSize(18).Bold().AlignCenter();
                        col.Item().Text("Employee Report")
                            .FontSize(14).AlignCenter();
                        col.Item().Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                            .FontSize(9).AlignCenter().FontColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);  // ID
                            columns.RelativeColumn(2);   // Name
                            columns.RelativeColumn(2);   // Email
                            columns.RelativeColumn(1.5f); // Phone
                            columns.RelativeColumn(1.5f); // Department
                            columns.RelativeColumn(1);   // Role
                            columns.RelativeColumn(1);   // Status
                            columns.RelativeColumn(1.5f); // DOJ
                        });

                        static IContainer HeaderCell(IContainer c) =>
                            c.Background(Colors.Purple.Darken2).Padding(5);

                        table.Header(header =>
                        {
                            foreach (var h in new[] { "ID", "Full Name", "Email", "Phone", "Department", "Role", "Status", "Joined" })
                                header.Cell().Element(HeaderCell)
                                    .Text(h).FontColor(Colors.White).Bold().FontSize(9);
                        });

                        bool alt = false;
                        foreach (var e in employees)
                        {
                            var bg = alt ? Colors.Grey.Lighten4 : Colors.White;
                            alt = !alt;

                            IContainer Cell(IContainer c) => c.Background(bg).BorderBottom(0.5f)
                                .BorderColor(Colors.Grey.Lighten2).Padding(5);

                            var statusColor = e.Status == "Active" ? Colors.Green.Darken2 : Colors.Red.Darken2;

                            table.Cell().Element(Cell).Text(e.EmployeeId.ToString());
                            table.Cell().Element(Cell).Text($"{e.FirstName} {e.LastName}");
                            table.Cell().Element(Cell).Text(e.Email).FontSize(8);
                            table.Cell().Element(Cell).Text(e.PhoneNumber);
                            table.Cell().Element(Cell).Text(e.Department?.DepartmentName ?? "-");
                            table.Cell().Element(Cell).Text(e.Role?.RoleName ?? "-");
                            table.Cell().Element(Cell).Text(e.Status).FontColor(statusColor).Bold();
                            table.Cell().Element(Cell).Text(e.DOJ.ToString("dd MMM yyyy"));
                        }
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text($"Total Employees: {employees.Count}").FontSize(9).Bold();
                            row.RelativeItem().AlignCenter().Text(x =>
                            {
                                x.Span("Page ").FontSize(9);
                                x.CurrentPageNumber().FontSize(9);
                                x.Span(" of ").FontSize(9);
                                x.TotalPages().FontSize(9);
                            });
                        });
                    });
                });
            }).GeneratePdf();
        }
    }
}