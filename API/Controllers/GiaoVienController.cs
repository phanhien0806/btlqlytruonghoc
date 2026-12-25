using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "GiaoVien")]
    public class GiaoVienController : ControllerBase
    {
        private readonly ILopHocService _lopHocService;
        private readonly IHocSinhService _hocSinhService;
        private readonly IDiemDanhService _diemDanhService;
        private readonly IDonXinNghiService _donXinNghiService;
        private readonly IKetQuaHocTapService _ketQuaService;
        private readonly ILienLacService _lienLacService;
        private readonly IBaoCaoService _baoCaoService;
        private readonly ISuKienService _suKienService;

        public GiaoVienController(
            ILopHocService lopHocService,
            IHocSinhService hocSinhService,
            IDiemDanhService diemDanhService,
            IDonXinNghiService donXinNghiService,
            IKetQuaHocTapService ketQuaService,
            ILienLacService lienLacService,
            IBaoCaoService baoCaoService,
            ISuKienService suKienService)
        {
            _lopHocService = lopHocService;
            _hocSinhService = hocSinhService;
            _diemDanhService = diemDanhService;
            _donXinNghiService = donXinNghiService;
            _ketQuaService = ketQuaService;
            _lienLacService = lienLacService;
            _baoCaoService = baoCaoService;
            _suKienService = suKienService;
        }

        // ==================== LỚP HỌC & HỌC SINH ====================
        [HttpGet("lop-hoc/get-all")]
        public IActionResult GetAllLopHoc() => Ok(_lopHocService.GetAll());

        [HttpGet("lop-hoc/{id}")]
        public IActionResult GetLopHocById(int id)
        {
            var data = _lopHocService.GetById(id);
            return data == null ? NotFound(new { message = "Không tìm thấy lớp học." }) : Ok(data);
        }

        [HttpGet("hoc-sinh/get-all")]
        public IActionResult GetAllHocSinh() => Ok(_hocSinhService.GetAll());

        [HttpGet("hoc-sinh/{id}")]
        public IActionResult GetHocSinhById(int id)
        {
            var data = _hocSinhService.GetById(id);
            return data == null ? NotFound(new { message = "Không tìm thấy học sinh." }) : Ok(data);
        }

        [HttpGet("hoc-sinh/search")]
        public IActionResult SearchHocSinh(
            [FromQuery] string tuKhoa = "", [FromQuery] int? lopHocId = null,
            [FromQuery] string sapXep = "HoTen", [FromQuery] bool tangDan = true,
            [FromQuery] int soTrang = 1, [FromQuery] int kichThuocTrang = 20)
            => Ok(_hocSinhService.Search(tuKhoa, lopHocId, sapXep, tangDan, soTrang, kichThuocTrang));

        [HttpPut("hoc-sinh/update")]
        public IActionResult UpdateHocSinh([FromBody] HocSinh hocSinh)
        {
            try
            {
                return _hocSinhService.Update(hocSinh)
                    ? Ok(new { message = "Cập nhật thông tin học sinh thành công." })
                    : BadRequest(new { message = "Cập nhật thất bại." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== ĐIỂM DANH ====================
        [HttpGet("diem-danh/danh-sach")]
        public IActionResult GetDiemDanh([FromQuery] int lopHocId, [FromQuery] DateTime ngay)
            => Ok(_diemDanhService.GetDanhSachDiemDanh(lopHocId, ngay));

        [HttpPost("diem-danh/thuc-hien")]
        public IActionResult ThucHienDiemDanh([FromBody] DiemDanh diemDanh)
        {
            try
            {
                return _diemDanhService.ThucHienDiemDanh(diemDanh)
                    ? Ok(new { message = "Điểm danh thành công." })
                    : BadRequest(new { message = "Điểm danh thất bại." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== DUYỆT ĐƠN XIN NGHỈ ====================
        [HttpGet("don-xin-nghi/danh-sach")]
        public IActionResult GetDonXinNghi([FromQuery] int? lopHocId, [FromQuery] string? trangThai)
            => Ok(_donXinNghiService.GetDanhSach(lopHocId, trangThai));

        [HttpPut("don-xin-nghi/duyet-don/{id}")]
        public IActionResult DuyetDon(int id, [FromQuery] string trangThai, [FromQuery] int nguoiDuyetId)
        {
            try
            {
                return _donXinNghiService.DuyetDon(id, trangThai, nguoiDuyetId)
                    ? Ok(new { message = "Đã xử lý đơn thành công." })
                    : BadRequest(new { message = "Đơn không tồn tại hoặc đã được xử lý." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== KẾT QUẢ HỌC TẬP ====================
        [HttpGet("ket-qua/theo-lop")]
        public IActionResult GetKetQuaByLop([FromQuery] int lopHocId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try { return Ok(_ketQuaService.GetByLopHoc(lopHocId, kyHoc)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("ket-qua/nhap-diem")]
        public IActionResult NhapDiem([FromBody] KetQuaHocTap kq)
        {
            try
            {
                int newId = _ketQuaService.Create(kq);
                return Ok(new { message = "Nhập điểm/nhận xét thành công.", id = newId });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("ket-qua/sua-diem")]
        public IActionResult SuaDiem([FromBody] KetQuaHocTap kq)
        {
            try
            {
                return _ketQuaService.Update(kq)
                    ? Ok(new { message = "Cập nhật điểm/nhận xét thành công." })
                    : BadRequest(new { message = "Cập nhật thất bại." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== LIÊN LẠC PHỤ HUYNH ====================
        [HttpGet("lien-lac/hop-thu-den/{nguoiNhanId}")]
        public IActionResult GetHopThuDen(int nguoiNhanId)
        {
            try { return Ok(_lienLacService.GetHopThuDen(nguoiNhanId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("lien-lac/theo-hoc-sinh/{hocSinhId}")]
        public IActionResult GetLienLacTheoHocSinh(int hocSinhId)
        {
            try { return Ok(_lienLacService.GetTheoHocSinh(hocSinhId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("lien-lac/gui-tin-nhan")]
        public IActionResult GuiTinNhan([FromBody] LienLacPhuHuynh lienLac)
        {
            try
            {
                long id = _lienLacService.GuiTinNhan(lienLac);
                return Ok(new { message = "Gửi tin nhắn thành công.", id });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("lien-lac/da-doc/{id}")]
        public IActionResult DanhDauDaDoc(long id)
        {
            return _lienLacService.DanhDauDaDoc(id)
                ? Ok(new { message = "Đã đánh dấu đọc." })
                : NotFound(new { message = "Không tìm thấy tin nhắn." });
        }

        // ==================== BÁO CÁO & SỰ KIỆN ====================
        [HttpGet("bao-cao/dashboard-chuyen-can")]
        public IActionResult GetDashboard([FromQuery] DateTime? ngay, [FromQuery] int? lopHocId)
            => Ok(_baoCaoService.GetDashboardChuyenCan(ngay, lopHocId));

        [HttpGet("bao-cao/xuat-phieu-diem/{hocSinhId}")]
        public IActionResult XuatPhieuDiem(int hocSinhId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try
            {
                var phieuDiem = _baoCaoService.XuatPhieuDiemHocSinh(hocSinhId, kyHoc);
                return phieuDiem == null ? NotFound(new { message = "Không tìm thấy học sinh." }) : Ok(phieuDiem);
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("bao-cao/lich-su-suc-khoe/{hocSinhId}")]
        public IActionResult GetLichSuSucKhoe(int hocSinhId)
        {
            try { return Ok(_baoCaoService.GetLichSuSucKhoe(hocSinhId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("su-kien/danh-sach")]
        public IActionResult GetSuKien([FromQuery] int? lopHocId)
            => Ok(_suKienService.GetDanhSachSuKien(lopHocId));

        [HttpGet("thong-bao/{nguoiDungId}")]
        public IActionResult GetThongBao(int nguoiDungId)
        {
            try { return Ok(_suKienService.GetThongBaoTheoNguoiDung(nguoiDungId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("thong-bao/da-doc/{id}")]
        public IActionResult DaDocThongBao(long id)
        {
            return _suKienService.DanhDauDaDocThongBao(id)
                ? Ok(new { message = "Đã đánh dấu đọc thông báo." })
                : NotFound(new { message = "Không tìm thấy thông báo." });
        }
    }
}