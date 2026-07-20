using CheckInProApiService.DTOs.UserDTO;
using CheckInProApiService.Interfaces.IUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckInProApiService.Controllers.UserCon
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng." });
            }

            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            var user = await _service.CreateAsync(request);
            if (user == null)
            {
                return BadRequest(new { message = "Thêm người dùng thất bại. Dữ liệu có thể không hợp lệ, đã tồn tại, hoặc vai trò không tồn tại." });
            }

            return Ok(new
            {
                message = "Thêm người dùng thành công!",
                user
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateUserRequest request)
        {
            var currentUser = await _service.GetByIdAsync(id);
            if (currentUser == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng." });
            }

            var user = await _service.UpdateAsync(id, request);
            if (user == null)
            {
                return BadRequest(new { message = "Cập nhật người dùng thất bại. Dữ liệu có thể không hợp lệ, đã tồn tại, hoặc vai trò không tồn tại." });
            }

            return Ok(new
            {
                message = "Cập nhật người dùng thành công!",
                user
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUser = await _service.GetByIdAsync(id);
            if (currentUser == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng." });
            }

            var deleted = await _service.DeleteAsync(id);
            if (deleted == false)
            {
                return BadRequest(new { message = "Xóa người dùng thất bại." });
            }

            return Ok(new { message = "Khóa người dùng thành công!" });
        }
    }
}

