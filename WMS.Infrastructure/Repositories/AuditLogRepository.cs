using Microsoft.EntityFrameworkCore;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;
using WMS.Infrastructure.Data;

namespace WMS.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly WMSDbContext _context;

        public AuditLogRepository(WMSDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(string entityName, int recordId, string action, int createdBy)
        {
            var log = new AuditLog
            {
                EntityName = entityName,
                RecordId = recordId,
                Action = action,
                CreatedBy = createdBy,
                CreatedOn = DateTime.Now
            };
            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync() =>
            await _context.AuditLogs
                .OrderByDescending(a => a.CreatedOn)
                .ToListAsync();

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName) =>
            await _context.AuditLogs
                .Where(a => a.EntityName == entityName)
                .OrderByDescending(a => a.CreatedOn)
                .ToListAsync();

        public async Task<IEnumerable<AuditLog>> GetByUserAsync(int userId) =>
            await _context.AuditLogs
                .Where(a => a.CreatedBy == userId)
                .OrderByDescending(a => a.CreatedOn)
                .ToListAsync();
    }
}