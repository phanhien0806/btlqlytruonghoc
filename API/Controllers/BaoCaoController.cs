using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc phải có JWT hợp lệ mới vào được Controller này
    public class BaoCaoController : ControllerBase
    {
        private readonly IBaoCaoService _baoCaoService;

        public BaoCaoController(IBaoCaoService baoCaoService)
        {
            _baoCaoService = baoCaoService;
        }

        // 1. Dashboard chuyên cần của các lớp (Admin và Giáo viên)
        [HttpGet("dashboard-chuyen-can")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult GetDashboard([FromQuery] DateTime? ngay, [FromQuery] int? lopHocId)
        {
            var data = _baoCaoService.GetDashboardChuyenCan(ngay, lopHocId);
            return Ok(data);
        }

        // 2. Xuất template phiếu điểm tổng hợp cho 1 học sinh (Admin, Giáo viên và Phụ huynh)
        [HttpGet("xuat-phieu-diem/{hocSinhId}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult XuatPhieuDiem(int hocSinhId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try
            {
                var phieuDiem = _baoCaoService.XuatPhieuDiemHocSinh(hocSinhId, kyHoc);
                if (phieuDiem == null) return NotFound(new { message = "Không tìm thấy học sinh." });
                return Ok(phieuDiem);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 3. Xem lịch sử cập nhật sức khỏe & chế độ ăn của học sinh (Admin, Giáo viên và Phụ huynh)
        [HttpGet("lich-su-suc-khoe/{hocSinhId}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetLichSuSucKhoe(int hocSinhId)
        {
            try
            {
                return Ok(_baoCaoService.GetLichSuSucKhoe(hocSinhId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}