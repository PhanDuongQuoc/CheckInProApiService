using CheckInProApiService.DTOs.DepartmentDTO;
using CheckInProApiService.Interfaces.IDepartment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckInProApiService.Controllers.DepartmentCon
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _service.GetAllAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var department = await _service.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound(new { message = "Không tìm thấy phòng ban." });
            }

            return Ok(department);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentRequest request)
        {
            var department = await _service.CreateAsync(request);
            if (department == null)
            {
                return BadRequest(new { message = "Thêm phòng ban thất bại. Tên phòng ban có thể đang trống hoặc đã tồn tại." });
            }

            return Ok(new
            {
                message = "Thêm phòng ban thành công!",
                department
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateDepartmentRequest request)
        {
            var currentDepartment = await _service.GetByIdAsync(id);
            if (currentDepartment == null)
            {
                return NotFound(new { message = "Không tìm thấy phòng ban." });
            }

            var department = await _service.UpdateAsync(id, request);
            if (department == null)
            {
                return BadRequest(new { message = "Cập nhật phòng ban thất bại. Tên phòng ban có thể đang trống hoặc đã tồn tại." });
            }

            return Ok(new
            {
                message = "Cập nhật phòng ban thành công!",
                department
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentDepartment = await _service.GetByIdAsync(id);
            if (currentDepartment == null)
            {
                return NotFound(new { message = "Không tìm thấy phòng ban." });
            }

            var deleted = await _service.DeleteAsync(id);
            if (deleted == false)
            {
                return BadRequest(new { message = "Không thể xóa phòng ban vì đang có nhân viên sử dụng." });
            }

            return Ok(new { message = "Xóa phòng ban thành công!" });
        }
    }
}

