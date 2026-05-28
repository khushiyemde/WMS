using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _auditLogService.GetAllAsync());

        [HttpGet("entity/{entityName}")]
        public async Task<IActionResult> GetByEntity(string entityName) =>
            Ok(await _auditLogService.GetByEntityAsync(entityName));

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId) =>
            Ok(await _auditLogService.GetByUserAsync(userId));
    }
}