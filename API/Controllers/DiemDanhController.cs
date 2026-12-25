using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DiemDanhController : ControllerBase
    {
        private readonly IDiemDanhService _diemDanhService;

        public DiemDanhController(IDiemDanhService diemDanhService)
        {
            _diemDanhService = diemDanhService;
        }

        // Lấy danh sách điểm danh theo lớp và ngày (Admin, Giáo viên, Phụ huynh đều có quyền Xem)
        [HttpGet("danh-sach")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetDanhSach([FromQuery] int lopHocId, [FromQuery] DateTime ngay)
        {
            var data = _diemDanhService.GetDanhSachDiemDanh(lopHocId, ngay);
            return Ok(data);
        }

        // Thực hiện lưu điểm danh cho 1 học sinh (chỉ Admin và Giáo viên)
        [HttpPost("thuc-hien")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult ThucHien([FromBody] DiemDanh diemDanh)
        {
            try
            {
                bool result = _diemDanhService.ThucHienDiemDanh(diemDanh);
                if (result) return Ok(new { message = "Điểm danh thành công." });
                return BadRequest(new { message = "Điểm danh thất bại." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}