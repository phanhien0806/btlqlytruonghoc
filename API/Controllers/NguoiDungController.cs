using System.Collections;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NguoiDungController(INguoiDungService nguoiDungService, IConfiguration configuration) : ControllerBase
    {
        // 1. Đăng nhập: cấp JWT; Swagger Gateway gửi token bằng Authorization: Bearer.
        [HttpPost("dang-nhap")]
        [AllowAnonymous]
        public IActionResult DangNhap([FromBody] DangNhapRequest req)
        {
            try
            {
                var result = nguoiDungService.DangNhap(req.Email ?? "", req.MatKhau ?? "");
                if (result == null)
                    return Unauthorized(new { message = "Email hoặc mật khẩu không chính xác." });

                var thongTin = LayThuocTinh(result, "ThongTinNguoiDung");
                var refreshToken = LayThuocTinh(result, "RefreshToken")?.ToString();
                var danhSachQuyen = LayThuocTinh(result, "DanhSachQuyen");
                var roles = LayDanhSachVaiTro(result);

                var jwtToken = TaoJwtToken(thongTin ?? result, roles);

                // Chỉ trả về 1 accessToken chuẩn JWT duy nhất
                return Ok(new
                {
                    accessToken = jwtToken,
                    refreshToken,
                    thongTinNguoiDung = thongTin,
                    vaiTro = roles,
                    danhSachQuyen
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. JWT là stateless; thao tác Logout ở Swagger xóa token khỏi phiên UI.
        [HttpPost("dang-xuat")]
        [AllowAnonymous]
        public IActionResult DangXuat()
        {
            return Ok(new { message = "Đã đăng xuất khỏi Swagger UI." });
        }

        // 3. Lấy danh sách người dùng (Chỉ Admin)
        [HttpGet("danh-sach")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetDanhSach([FromQuery] string? vaiTro)
        {
            return Ok(nguoiDungService.GetDanhSach(vaiTro));
        }

        // 4. Xem danh sách con của 1 Phụ huynh
        [HttpGet("phu-huynh/{phuHuynhId}/hoc-sinh")]
        [Authorize(Roles = "Admin,GiaoVien,PhuHuynh")]
        public IActionResult GetHocSinhCuaPhuHuynh(int phuHuynhId)
        {
            try
            {
                return Ok(nguoiDungService.GetHocSinhCuaPhuHuynh(phuHuynhId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private string TaoJwtToken(object userObj, List<string> roles)
        {
            var jwt = configuration.GetSection("Jwt");
            var secretKey = jwt["SecretKey"]
                ?? throw new InvalidOperationException("Chưa cấu hình Jwt:SecretKey trong appsettings.json");

            var userId = LayChuoi(userObj, "Id", "NguoiDungId") ?? "0";
            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, userId)
            ];

            foreach (var role in roles)
            {
                claims.Add(new(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static object? LayThuocTinh(object obj, string name)
        {
            if (obj is IDictionary<string, object> genericDict)
            {
                foreach (var kvp in genericDict)
                {
                    if (string.Equals(kvp.Key, name, StringComparison.OrdinalIgnoreCase))
                        return kvp.Value;
                }
            }

            if (obj is IDictionary dict)
            {
                foreach (DictionaryEntry entry in dict)
                {
                    if (string.Equals(entry.Key?.ToString(), name, StringComparison.OrdinalIgnoreCase))
                        return entry.Value;
                }
            }

            var prop = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            return prop?.GetValue(obj);
        }

        private static string? LayChuoi(object obj, params string[] names)
        {
            foreach (var name in names)
            {
                var val = LayThuocTinh(obj, name)?.ToString();
                if (!string.IsNullOrWhiteSpace(val)) return val;
            }
            return null;
        }

        private static List<string> LayDanhSachVaiTro(object obj)
        {
            List<string> roles = [];
            string[] rolePropNames = ["VaiTro", "TenVaiTro", "Role", "VaiTros", "DanhSachVaiTro", "Roles"];

            foreach (var name in rolePropNames)
            {
                var val = LayThuocTinh(obj, name);
                if (val == null) continue;

                if (val is string str && !string.IsNullOrWhiteSpace(str))
                {
                    roles.AddRange(str.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                    break;
                }

                if (val is IEnumerable list)
                {
                    foreach (var item in list)
                    {
                        var r = item?.ToString();
                        if (!string.IsNullOrWhiteSpace(r)) roles.Add(r);
                    }
                    if (roles.Count > 0) break;
                }
            }

            return roles;
        }
    }
}
