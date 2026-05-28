using WMS.Domain.Entities;

namespace WMS.Domain.Interfaces
{
    public interface IAuditLogRepository
    {
        Task LogAsync(string entityName, int recordId, string action, int createdBy);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName);
        Task<IEnumerable<AuditLog>> GetByUserAsync(int userId);
    }
}