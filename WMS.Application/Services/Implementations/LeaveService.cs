using AutoMapper;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;

namespace WMS.Application.Services.Implementations
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IAuditLogService _auditLogService;
        private readonly IMapper _mapper;

        public LeaveService(
            ILeaveRepository leaveRepository,
            IAuditLogService auditLogService,
            IMapper mapper)
        {
            _leaveRepository = leaveRepository;
            _auditLogService = auditLogService;
            _mapper = mapper;
        }

        public async Task<LeaveDTO> ApplyLeaveAsync(ApplyLeaveDTO dto)
        {
            var leave = _mapper.Map<LeaveRequest>(dto);
            leave.Status = "Pending";
            leave.AppliedOn = DateTime.Now;
            var created = await _leaveRepository.AddAsync(leave);
            await _auditLogService.LogAsync("Leave", created.LeaveId, "Apply", dto.EmpId);
            return _mapper.Map<LeaveDTO>(created);
        }

        public async Task<LeaveDTO> ApproveRejectLeaveAsync(ApproveLeaveDTO dto)
        {
            var leave = await _leaveRepository.GetByIdAsync(dto.LeaveId)
                ?? throw new Exception("Leave request not found");

            leave.Status = dto.Status;
            leave.ApprovedBy = dto.ApprovedBy;
            leave.ApprovedOn = DateTime.Now;

            var updated = await _leaveRepository.UpdateAsync(leave);
            await _auditLogService.LogAsync(
                "Leave", leave.LeaveId,
                dto.Status == "Approved" ? "Approve" : "Reject",
                dto.ApprovedBy);
            return _mapper.Map<LeaveDTO>(updated);
        }

        public async Task<bool> CancelLeaveAsync(int leaveId, int cancelledBy = 0)
        {
            var leave = await _leaveRepository.GetByIdAsync(leaveId);
            if (leave == null) return false;
            leave.Status = "Cancelled";
            await _leaveRepository.UpdateAsync(leave);
            await _auditLogService.LogAsync("Leave", leaveId, "Cancel", cancelledBy);
            return true;
        }

        public async Task<IEnumerable<LeaveDTO>> GetByEmployeeIdAsync(int empId) =>
            _mapper.Map<IEnumerable<LeaveDTO>>(
                await _leaveRepository.GetByEmployeeIdAsync(empId));

        public async Task<IEnumerable<LeaveDTO>> GetPendingLeavesAsync() =>
            _mapper.Map<IEnumerable<LeaveDTO>>(
                await _leaveRepository.GetPendingLeavesAsync());
    }
}