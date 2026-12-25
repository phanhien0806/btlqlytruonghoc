using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HocSinhController : ControllerBase
    {
        private readonly IHocSinhService _hocSinhService;

        public HocSinhController(IHocSinhService hocSinhService)
        {
            _hocSinhService = hocSinhService;
        }

        // Xem toàn bộ danh sách học sinh (Admin và Giáo viên)
        [HttpGet("get-all")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult GetAll()
        {
            return Ok(_hocSinhService.GetAll());
        }

        // Xem chi tiết hồ sơ 1 học sinh (Admin, Giáo viên và Phụ huynh)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetById(int id)
        {
            var data = _hocSinhService.GetById(id);
            if (data == null) return NotFound(new { message = "Không tìm thấy học sinh." });
            return Ok(data);
        }

        // Thêm học sinh mới (chỉ Admin)
        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] HocSinh hocSinh)
        {
            try
            {
                int newId = _hocSinhService.Create(hocSinh);
                return Ok(new { message = "Thêm thành công", id = newId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Cập nhật hồ sơ, sức khỏe, chế độ ăn, chuyển lớp (Admin và Giáo viên)
        [HttpPut("update")]
        [Authorize(Roles = "Admin,GiaoVien")]
        public IActionResult Update([FromBody] HocSinh hocSinh)
        {
            try
            {
                bool result = _hocSinhService.Update(hocSinh);
                if (result) return Ok(new { message = "Cập nhật thành công." });
                return BadRequest(new { message = "Cập nhật thất bại." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xóa mềm học sinh (chỉ Admin)
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id, [FromQuery] int nguoiCapNhat = 1)
        {
            bool result = _hocSinhService.Delete(id, nguoiCapNhat);
            if (result) return Ok(new { message = "Đã xóa học sinh." });
            return BadRequest(new { message = "Xóa thất bại." });
        }

        // Tìm kiếm, lọc, sắp xếp, phân trang học sinh (Admin, Giáo viên và Phụ huynh)
        [HttpGet("search")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult Search([FromQuery] string tuKhoa = "", [FromQuery] int? lopHocId = null,
                                    [FromQuery] string sapXep = "HoTen", [FromQuery] bool tangDan = true,
                                    [FromQuery] int soTrang = 1, [FromQuery] int kichThuocTrang = 20)
        {
            var data = _hocSinhService.Search(tuKhoa, lopHocId, sapXep, tangDan, soTrang, kichThuocTrang);
            return Ok(data);
        }
    }
}