using AutoMapper;
using WMS.Application.DTOs;
using WMS.Application.Services.Interfaces;
using WMS.Domain.Entities;
using WMS.Domain.Interfaces;

namespace WMS.Application.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IUserLoginRepository _userLoginRepository;
        private readonly IAuditLogService _auditLogService;
        private readonly IMapper _mapper;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IUserLoginRepository userLoginRepository,
            IAuditLogService auditLogService,
            IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _userLoginRepository = userLoginRepository;
            _auditLogService = auditLogService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync() =>
            _mapper.Map<IEnumerable<EmployeeDTO>>(await _employeeRepository.GetAllAsync());

        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id) =>
            _mapper.Map<EmployeeDTO>(await _employeeRepository.GetByIdAsync(id));

        public async Task<EmployeeDTO> CreateEmployeeAsync(CreateEmployeeDTO dto, int createdBy = 0)
        {
            var employee = _mapper.Map<Employee>(dto);
            var created = await _employeeRepository.AddAsync(employee);

            var username = (dto.FirstName + "." + dto.LastName).ToLower().Replace(" ", "");
            if (await _userLoginRepository.GetByUsernameAsync(username) == null)
            {
                await _userLoginRepository.AddAsync(new UserLogin
                {
                    Username = username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("WMS@1234"),
                    RoleId = dto.RoleId,
                    EmployeeId = created.EmployeeId
                });
            }

            await _auditLogService.LogAsync("Employee", created.EmployeeId, "Create", createdBy);
            return _mapper.Map<EmployeeDTO>(created);
        }

        public async Task<EmployeeDTO> UpdateEmployeeAsync(UpdateEmployeeDTO dto, int updatedBy = 0)
        {
            var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId)
                ?? throw new Exception("Employee not found");

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.PhoneNumber = dto.PhoneNumber;
            employee.Gender = dto.Gender;
            employee.DepartmentId = dto.DepartmentId;
            employee.RoleId = dto.RoleId;
            employee.Status = dto.Status;
            employee.UpdatedOn = DateTime.Now;

            var updated = await _employeeRepository.UpdateAsync(employee);
            await _auditLogService.LogAsync("Employee", updated.EmployeeId, "Update", updatedBy);
            return _mapper.Map<EmployeeDTO>(updated);
        }

        public async Task<bool> DeleteEmployeeAsync(int id, int deletedBy = 0)
        {
            var result = await _employeeRepository.DeleteAsync(id);
            if (result)
                await _auditLogService.LogAsync("Employee", id, "Delete", deletedBy);
            return result;
        }

        public async Task<IEnumerable<EmployeeDTO>> GetByDepartmentAsync(int departmentId) =>
            _mapper.Map<IEnumerable<EmployeeDTO>>(
                await _employeeRepository.GetByDepartmentAsync(departmentId));
    }
}