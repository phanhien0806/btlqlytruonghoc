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
    public class KetQuaHocTapController : ControllerBase
    {
        private readonly IKetQuaHocTapService _ketQuaService;

        public KetQuaHocTapController(IKetQuaHocTapService ketQuaService)
        {
            _ketQuaService = ketQuaService;
        }

        // Lấy bảng điểm / nhận xét của 1 lớp (Admin, Giáo viên và Phụ huynh đều có quyền Xem)
        [HttpGet("theo-lop")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetByLopHoc([FromQuery] int lopHocId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try
            {
                var data = _ketQuaService.GetByLopHoc(lopHocId, kyHoc);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Nhập điểm (Tiểu học) / nhận xét (Mầm non) mới (chỉ Admin và Giáo viên)
        [HttpPost("nhap-diem")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult Create([FromBody] KetQuaHocTap kq)
        {
            try
            {
                int newId = _ketQuaService.Create(kq);
                return Ok(new { message = "Nhập điểm thành công.", id = newId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Sửa điểm / nhận xét (chỉ Admin và Giáo viên)
        [HttpPut("sua-diem")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult Update([FromBody] KetQuaHocTap kq)
        {
            try
            {
                bool result = _ketQuaService.Update(kq);
                if (result) return Ok(new { message = "Cập nhật thành công." });
                return BadRequest(new { message = "Cập nhật thất bại." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xóa kết quả học tập (chỉ Admin)
        [HttpDelete("xoa-diem/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            bool result = _ketQuaService.Delete(id);
            if (result) return Ok(new { message = "Xóa điểm thành công." });
            return BadRequest(new { message = "Xóa điểm thất bại." });
        }
    }
}