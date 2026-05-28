using WMS.Application.Services.Interfaces;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;

namespace WMS.Application.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogAsync(string entityName, int recordId, string action, int createdBy) =>
            await _auditLogRepository.LogAsync(entityName, recordId, action, createdBy);

        public async Task<IEnumerable<AuditLog>> GetAllAsync() =>
            await _auditLogRepository.GetAllAsync();

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName) =>
            await _auditLogRepository.GetByEntityAsync(entityName);

        public async Task<IEnumerable<AuditLog>> GetByUserAsync(int userId) =>
            await _auditLogRepository.GetByUserAsync(userId);
    }
}