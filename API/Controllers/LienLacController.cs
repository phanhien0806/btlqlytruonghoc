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
    public class LienLacController : ControllerBase
    {
        private readonly ILienLacService _lienLacService;

        public LienLacController(ILienLacService lienLacService)
        {
            _lienLacService = lienLacService;
        }

        // Xem hộp thư đến (Admin, Giáo viên và Phụ huynh)
        [HttpGet("hop-thu-den/{nguoiNhanId}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetHopThuDen(int nguoiNhanId)
        {
            try
            {
                return Ok(_lienLacService.GetHopThuDen(nguoiNhanId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xem lịch sử liên lạc theo học sinh (Admin, Giáo viên và Phụ huynh)
        [HttpGet("theo-hoc-sinh/{hocSinhId}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetTheoHocSinh(int hocSinhId)
        {
            try
            {
                return Ok(_lienLacService.GetTheoHocSinh(hocSinhId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Gửi tin nhắn trao đổi giữa phụ huynh và giáo viên (Admin, Giáo viên và Phụ huynh)
        [HttpPost("gui-tin-nhan")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GuiTinNhan([FromBody] LienLacPhuHuynh lienLac)
        {
            try
            {
                long id = _lienLacService.GuiTinNhan(lienLac);
                return Ok(new { message = "Gửi tin nhắn thành công.", id = id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Đánh dấu đã đọc tin nhắn khi người nhận mở xem (Admin, Giáo viên và Phụ huynh)
        [HttpPut("da-doc/{id}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult DanhDauDaDoc(long id)
        {
            bool result = _lienLacService.DanhDauDaDoc(id);
            if (result) return Ok(new { message = "Đã đánh dấu đọc." });
            return NotFound(new { message = "Không tìm thấy tin nhắn." });
        }
    }
}