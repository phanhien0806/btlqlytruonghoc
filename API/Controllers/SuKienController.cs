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
    public class SuKienController : ControllerBase
    {
        private readonly ISuKienService _suKienService;

        public SuKienController(ISuKienService suKienService)
        {
            _suKienService = suKienService;
        }

        // Lấy danh sách sự kiện toàn trường / theo lớp (Admin, Giáo viên và Phụ huynh đều có quyền Xem)
        [HttpGet("danh-sach")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetDanhSach([FromQuery] int? lopHocId)
        {
            return Ok(_suKienService.GetDanhSachSuKien(lopHocId));
        }

        // Tạo sự kiện mới (chỉ Admin)
        [HttpPost("tao-moi")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] SuKien suKien)
        {
            try
            {
                int id = _suKienService.CreateSuKien(suKien);
                return Ok(new { message = "Tạo sự kiện thành công.", id = id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xóa sự kiện (chỉ Admin)
        [HttpDelete("xoa/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            if (_suKienService.DeleteSuKien(id))
                return Ok(new { message = "Đã xóa sự kiện." });
            return NotFound(new { message = "Không tìm thấy sự kiện." });
        }

        // Xem thông báo của người dùng (Admin, Giáo viên và Phụ huynh)
        [HttpGet("thong-bao/{nguoiDungId}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetThongBao(int nguoiDungId)
        {
            try
            {
                return Ok(_suKienService.GetThongBaoTheoNguoiDung(nguoiDungId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Đánh dấu đã đọc thông báo (Admin, Giáo viên và Phụ huynh)
        [HttpPut("thong-bao/da-doc/{id}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult DaDocThongBao(long id)
        {
            if (_suKienService.DanhDauDaDocThongBao(id))
                return Ok(new { message = "Đã đánh dấu đọc thông báo." });
            return NotFound(new { message = "Không tìm thấy thông báo." });
        }
    }
}