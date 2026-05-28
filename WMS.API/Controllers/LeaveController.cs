using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;

namespace WMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplyLeaveDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                return Ok(await _leaveService.ApplyLeaveAsync(dto));
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveReject([FromBody] ApproveLeaveDTO dto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim == null)
                    return Unauthorized(new { message = "User identity not found in token" });

                dto.ApprovedBy = int.Parse(userIdClaim);
                return Ok(await _leaveService.ApproveRejectLeaveAsync(dto));
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("cancel/{leaveId}")]
        public async Task<IActionResult> Cancel(int leaveId)
        {
            var result = await _leaveService.CancelLeaveAsync(leaveId, GetUserId());
            return result
                ? Ok(new { message = "Leave cancelled successfully" })
                : NotFound(new { message = "Leave request not found" });
        }

        [HttpGet("employee/{empId}")]
        public async Task<IActionResult> GetByEmployee(int empId) =>
            Ok(await _leaveService.GetByEmployeeIdAsync(empId));

        [HttpGet("pending")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetPending() =>
            Ok(await _leaveService.GetPendingLeavesAsync());
    }
}