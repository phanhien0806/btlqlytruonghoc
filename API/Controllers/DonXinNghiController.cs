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
    public class DonXinNghiController : ControllerBase
    {
        private readonly IDonXinNghiService _donXinNghiService;

        public DonXinNghiController(IDonXinNghiService donXinNghiService)
        {
            _donXinNghiService = donXinNghiService;
        }

        // Lấy danh sách đơn (Admin, Giáo viên và Phụ huynh đều có quyền Xem)
        [HttpGet("danh-sach")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetDanhSach([FromQuery] int? lopHocId, [FromQuery] string? trangThai)
        {
            var data = _donXinNghiService.GetDanhSach(lopHocId, trangThai);
            return Ok(data);
        }

        // Phụ huynh gửi đơn xin nghỉ (Admin và Phụ huynh)
        [HttpPost("tao-don")]
        [Authorize(Roles = "Admin,PhuHuynh")]
        public IActionResult TaoDon([FromBody] DonXinNghi don)
        {
            try
            {
                int newId = _donXinNghiService.TaoDon(don);
                return Ok(new { message = "Gửi đơn xin nghỉ thành công.", id = newId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Giáo viên duyệt hoặc từ chối đơn (Admin và Giáo viên)
        [HttpPut("duyet-don/{id}")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult DuyetDon(int id, [FromQuery] string trangThai, [FromQuery] int nguoiDuyetId)
        {
            try
            {
                bool result = _donXinNghiService.DuyetDon(id, trangThai, nguoiDuyetId);
                if (result) return Ok(new { message = "Đã xử lý đơn thành công." });
                return BadRequest(new { message = "Xử lý thất bại. Đơn không tồn tại hoặc đã được xử lý trước đó." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}