using CheckInProApiService.DTOs.EmployeeDTO;
using CheckInProApiService.Interfaces.IEmployee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckInProApiService.Controllers.EmployeeCon
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound(new { message = "Không tìm thấy nhân viên." });
            }

            return Ok(employee);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeRequest request)
        {
            var employee = await _service.CreateAsync(request);
            if (employee == null)
            {
                return BadRequest(new { message = "Thêm nhân viên thất bại. Dữ liệu có thể không hợp lệ, phòng ban không tồn tại, hoặc tài khoản đã được gán." });
            }

            return Ok(new
            {
                message = "Thêm nhân viên thành công!",
                employee
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEmployeeRequest request)
        {
            var currentEmployee = await _service.GetByIdAsync(id);
            if (currentEmployee == null)
            {
                return NotFound(new { message = "Không tìm thấy nhân viên." });
            }

            var employee = await _service.UpdateAsync(id, request);
            if (employee == null)
            {
                return BadRequest(new { message = "Cập nhật nhân viên thất bại. Dữ liệu có thể không hợp lệ, phòng ban không tồn tại, hoặc tài khoản đã được gán." });
            }

            return Ok(new
            {
                message = "Cập nhật nhân viên thành công!",
                employee
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentEmployee = await _service.GetByIdAsync(id);
            if (currentEmployee == null)
            {
                return NotFound(new { message = "Không tìm thấy nhân viên." });
            }

            var deleted = await _service.DeleteAsync(id);
            if (deleted == false)
            {
                return BadRequest(new { message = "Cập nhật trạng thái nhân viên thất bại." });
            }

            return Ok(new { message = "Ngừng hoạt động nhân viên thành công!" });
        }
    }
}

