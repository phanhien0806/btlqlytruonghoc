using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LopHocController : ControllerBase
    {
        private readonly ILopHocService _lopHocService;

        public LopHocController(ILopHocService lopHocService)
        {
            _lopHocService = lopHocService;
        }

        // Xem danh sách lớp Mầm non / Tiểu học (Admin, Giáo viên và Phụ huynh)
        [HttpGet("get-all")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetAll()
        {
            return Ok(_lopHocService.GetAll());
        }

        // Xem chi tiết 1 lớp học (Admin, Giáo viên và Phụ huynh)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetById(int id)
        {
            var data = _lopHocService.GetById(id);
            if (data == null) return NotFound(new { message = "Không tìm thấy lớp học." });
            return Ok(data);
        }

        // Thêm lớp học mới (chỉ Admin)
        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] LopHoc lopHoc)
        {
            try
            {
                int newId = _lopHocService.Create(lopHoc);
                return Ok(new { message = "Thêm lớp học thành công", id = newId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Cập nhật tên lớp, cấp học, năm học, giáo viên chủ nhiệm (chỉ Admin)
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update([FromBody] LopHoc lopHoc)
        {
            try
            {
                bool result = _lopHocService.Update(lopHoc);
                if (result) return Ok(new { message = "Cập nhật thành công." });
                return BadRequest(new { message = "Cập nhật thất bại." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xóa mềm lớp học (chỉ Admin)
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            bool result = _lopHocService.Delete(id);
            if (result) return Ok(new { message = "Đã xóa lớp học." });
            return BadRequest(new { message = "Xóa thất bại." });
        }
    }
}