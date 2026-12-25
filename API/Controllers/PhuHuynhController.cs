using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "PhuHuynh")]
    public class PhuHuynhController : ControllerBase
    {
        private readonly INguoiDungService _nguoiDungService;
        private readonly IHocSinhService _hocSinhService;
        private readonly ILopHocService _lopHocService;
        private readonly IDiemDanhService _diemDanhService;
        private readonly IDonXinNghiService _donXinNghiService;
        private readonly IKetQuaHocTapService _ketQuaService;
        private readonly ILienLacService _lienLacService;
        private readonly IBaoCaoService _baoCaoService;
        private readonly ISuKienService _suKienService;

        public PhuHuynhController(
            INguoiDungService nguoiDungService,
            IHocSinhService hocSinhService,
            ILopHocService lopHocService,
            IDiemDanhService diemDanhService,
            IDonXinNghiService donXinNghiService,
            IKetQuaHocTapService ketQuaService,
            ILienLacService lienLacService,
            IBaoCaoService baoCaoService,
            ISuKienService suKienService)
        {
            _nguoiDungService = nguoiDungService;
            _hocSinhService = hocSinhService;
            _lopHocService = lopHocService;
            _diemDanhService = diemDanhService;
            _donXinNghiService = donXinNghiService;
            _ketQuaService = ketQuaService;
            _lienLacService = lienLacService;
            _baoCaoService = baoCaoService;
            _suKienService = suKienService;
        }

        // ==================== THÔNG TIN CON & SỨC KHỎE ====================
        [HttpGet("hoc-sinh/danh-sach-con/{phuHuynhId}")]
        public IActionResult GetDanhSachCon(int phuHuynhId)
        {
            try { return Ok(_nguoiDungService.GetHocSinhCuaPhuHuynh(phuHuynhId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("hoc-sinh/{id}")]
        public IActionResult GetHocSinhById(int id)
        {
            var data = _hocSinhService.GetById(id);
            return data == null ? NotFound(new { message = "Không tìm thấy học sinh." }) : Ok(data);
        }

        [HttpGet("hoc-sinh/lich-su-suc-khoe/{hocSinhId}")]
        public IActionResult GetLichSuSucKhoe(int hocSinhId)
        {
            try { return Ok(_baoCaoService.GetLichSuSucKhoe(hocSinhId)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("lop-hoc/{id}")]
        public IActionResult GetLopHocById(int id)
        {
            var data = _lopHocService.GetById(id);
            return data == null ? NotFound(new { message = "Không tìm thấy lớp học." }) : Ok(data);
        }

        // ==================== ĐIỂM DANH & ĐƠN XIN NGHỈ ====================
        [HttpGet("diem-danh/danh-sach")]
        public IActionResult GetDiemDanh([FromQuery] int lopHocId, [FromQuery] DateTime ngay)
            => Ok(_diemDanhService.GetDanhSachDiemDanh(lopHocId, ngay));

        [HttpGet("don-xin-nghi/danh-sach")]
        public IActionResult GetDonXinNghi([FromQuery] int? lopHocId, [FromQuery] string? trangThai)
            => Ok(_donXinNghiService.GetDanhSach(lopHocId, trangThai));

        [HttpPost("don-xin-nghi/tao-don")]
        public IActionResult TaoDonXinNghi([FromBody] DonXinNghi don)
        {
            try
            {
                int newId = _donXinNghiService.TaoDon(don);
                return Ok(new { message = "Gửi đơn xin nghỉ thành công.", id = newId });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== KẾT QUẢ HỌC TẬP & PHIẾU ĐIỂM ====================
        [HttpGet("ket-qua/theo-lop")]
        public IActionResult GetKetQuaByLop([FromQuery] int lopHocId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try { return Ok(_ketQuaService.GetByLopHoc(lopHocId, kyHoc)); }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("ket-qua/xuat-phieu-diem/{hocSinhId}")]
        public IActionResult XuatPhieuDiem(int hocSinhId, [FromQuery] string kyHoc = "Học kỳ 1")
        {
            try
            {
                var phieuDiem = _baoCaoService.XuatPhieuDiemHocSinh(hocSinhId, kyHoc);
                return phieuDiem == null ? NotFound(new { message = "Không tìm thấy học sinh." }) : Ok(phieuDiem);
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ==================== LIÊN LẠC GIÁO VIÊN ====================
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

        // ==================== SỰ KIỆN & THÔNG BÁO ====================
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