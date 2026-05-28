using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Swashbuckle.AspNetCore.Annotations;

namespace WMS.Application.DTOs
{
    public class ProjectDTO
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
    }

    public class CreateProjectDTO
    {
        [Required]
        [MaxLength(100)]
        [SwaggerSchema(Description = "Name of the project")]
        public string ProjectName { get; set; }

        [SwaggerSchema(Description = "Optional. ID of an existing client. Leave null if no client.")]
        public int? ClientId { get; set; }

        [SwaggerSchema(Description = "Optional. Format: 2026-06-01T00:00:00")]
        public DateTime? StartDate { get; set; }

        [SwaggerSchema(Description = "Optional. Format: 2026-12-31T00:00:00")]
        public DateTime? EndDate { get; set; }
    }

    public class UpdateProjectDTO
    {
        [JsonIgnore]
        public int ProjectId { get; set; }

        [Required]
        [MaxLength(100)]
        [SwaggerSchema(Description = "Updated project name")]
        public string ProjectName { get; set; }

        [SwaggerSchema(Description = "Optional. ID of an existing client. Leave null if no client.")]
        public int? ClientId { get; set; }

        [SwaggerSchema(Description = "Optional. Format: 2026-06-01T00:00:00")]
        public DateTime? StartDate { get; set; }

        [SwaggerSchema(Description = "Optional. Format: 2026-12-31T00:00:00")]
        public DateTime? EndDate { get; set; }

        [SwaggerSchema(Description = "Allowed values: Active, Completed, OnHold, Cancelled")]
        public string Status { get; set; }
    }

    public class AssignEmployeeDTO
    {
        [Required]
        [SwaggerSchema(Description = "ID of the employee to assign")]
        public int EmpId { get; set; }

        [Required]
        [SwaggerSchema(Description = "ID of the project to assign the employee to")]
        public int ProjectId { get; set; }
    }

    public class RemoveEmployeeDTO
    {
        [Required]
        [SwaggerSchema(Description = "AllocationId returned when employee was assigned")]
        public int AllocationId { get; set; }

        [JsonIgnore]
        public string RemovedBy { get; set; }
    }

    public class AssignedEmployeeDTO
    {
        public int AllocationId { get; set; }
        public int EmpId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public DateTime AssignedOn { get; set; }
        public string AssignedBy { get; set; }
        public bool IsActive { get; set; }
        public string? RemovedBy { get; set; }
        public DateTime? RemovedOn { get; set; }
    }

    public class AllocationHistoryDTO
    {
        public int AllocationId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int EmpId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public DateTime AssignedOn { get; set; }
        public string AssignedBy { get; set; }
        public bool IsActive { get; set; }
        public string? RemovedBy { get; set; }
        public DateTime? RemovedOn { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
