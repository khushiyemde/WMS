using System.ComponentModel.DataAnnotations;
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

    public class AssignEmployeeDTO
    {
        [Required]
        public int EmpId { get; set; }
        [Required]
        public int ProjectId { get; set; }
       
      
    }

    public class AssignedEmployeeDTO
    {
        public int AllocationId { get; set; }
        public int EmpId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime AssignedOn { get; set; }
        public string AssignedBy { get; set; }
    }
}
