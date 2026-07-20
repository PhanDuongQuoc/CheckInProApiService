using CheckInProApiService.DTOs.RoleDTO;
using CheckInProApiService.Interfaces.IRole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckInProApiService.Controllers.RoleCon
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {

        private readonly IRoleService __service;
        public RoleController(IRoleService service)
        {
            __service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await __service.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var role = await __service.GetByIdAsync(id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò." });
            }

            return Ok(role);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleRequest request)
        {
            var role = await __service.CreateAsync(request);
            if (role == null)
            {
                return BadRequest(new { message = "Thêm vai trò thất bại. Tên vai trò có thể đang trống hoặc đã tồn tại." });
            }

            return Ok(new
            {
                message = "Thêm vai trò thành công!",
                role
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRoleRequest request)
        {
            var currentRole = await __service.GetByIdAsync(id);
            if (currentRole == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò." });
            }

            var role = await __service.UpdateAsync(id, request);
            if (role == null)
            {
                return BadRequest(new { message = "Cập nhật vai trò thất bại. Tên vai trò có thể đang trống hoặc đã tồn tại." });
            }

            return Ok(new
            {
                message = "Cập nhật vai trò thành công!",
                role
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentRole = await __service.GetByIdAsync(id);
            if (currentRole == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò." });
            }

            var deleted = await __service.DeleteAsync(id);
            if (deleted == false)
            {
                return BadRequest(new { message = "Không thể xóa vai trò vì đang có người dùng sử dụng." });
            }

            return Ok(new { message = "Xóa vai trò thành công!" });
        }


    }
}

