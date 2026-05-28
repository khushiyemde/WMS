using WMS.Domain.Entities;

namespace WMS.Application.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(string entityName, int recordId, string action, int createdBy);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName);
        Task<IEnumerable<AuditLog>> GetByUserAsync(int userId);
    }
}