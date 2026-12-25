using System.Collections;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ApiGateway.Helpers;
using BLL.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiGateway
{
    /// <summary>
    /// Middleware xác thực và cấp phát JWT trực tiếp tại API Gateway qua endpoint POST /api/token.
    /// </summary>
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AppSettings _appSettings;

        public JwtMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)
        {
            _next = next;
            _appSettings = appSettings.Value;
        }

        public Task InvokeAsync(HttpContext context, INguoiDungService nguoiDungService)
        {
            if (!context.Request.Path.Equals("/api/token", StringComparison.OrdinalIgnoreCase))
            {
                return _next(context);
            }

            if (HttpMethods.IsPost(context.Request.Method))
            {
                return GenerateTokenAsync(context, nguoiDungService);
            }

            context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
            context.Response.ContentType = "application/json; charset=utf-8";
            return context.Response.WriteAsJsonAsync(new
            {
                code = (int)HttpStatusCode.MethodNotAllowed,
                message = "Chỉ hỗ trợ phương thức POST cho /api/token."
            });
        }

        private async Task GenerateTokenAsync(HttpContext context, INguoiDungService nguoiDungService)
        {
            var (emailInput, matKhau) = await DocThongTinDangNhapAsync(context);

            if (string.IsNullOrWhiteSpace(emailInput) || string.IsNullOrWhiteSpace(matKhau))
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsJsonAsync(new
                {
                    code = (int)HttpStatusCode.BadRequest,
                    message = "Vui lòng nhập đầy đủ email và mật khẩu."
                });
                return;
            }

            object? result;
            try
            {
                result = nguoiDungService.DangNhap(emailInput, matKhau);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsJsonAsync(new
                {
                    code = (int)HttpStatusCode.BadRequest,
                    message = ex.Message
                });
                return;
            }

            if (result == null)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsJsonAsync(new
                {
                    code = (int)HttpStatusCode.Unauthorized,
                    message = "Email hoặc mật khẩu không chính xác."
                });
                return;
            }

            var thongTin = LayThuocTinh(result, "ThongTinNguoiDung") ?? result;
            var refreshToken = LayThuocTinh(result, "RefreshToken")?.ToString();
            var danhSachQuyen = LayThuocTinh(result, "DanhSachQuyen");
            var roles = LayDanhSachVaiTro(result);

            var userId = LayChuoi(thongTin, "Id", "NguoiDungId") ?? "0";
            var hoTen = LayChuoi(thongTin, "HoTen") ?? string.Empty;
            var email = LayChuoi(thongTin, "Email") ?? emailInput;
            var soDienThoai = LayChuoi(thongTin, "SoDienThoai");

            var expireHours = _appSettings.ExpireHours > 0 ? _appSettings.ExpireHours : 8;
            var accessToken = TaoJwtToken(userId, hoTen, email, roles, expireHours);

            var response = new
            {
                accessToken,
                refreshToken,
                expiresIn = expireHours * 3600,
                nguoiDung = new
                {
                    id = int.TryParse(userId, out var parsedId) ? parsedId : 0,
                    email,
                    hoTen,
                    soDienThoai,
                    vaiTro = roles,
                    danhSachQuyen
                }
            };

            context.Response.StatusCode = (int)HttpStatusCode.OK;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }

        private static async Task<(string? Email, string? MatKhau)> DocThongTinDangNhapAsync(HttpContext context)
        {
            if (context.Request.HasFormContentType)
            {
                var form = await context.Request.ReadFormAsync();
                var email = LayGiaTriForm(form, "Email", "email", "Taikhoan", "TaiKhoan", "username");
                var matKhau = LayGiaTriForm(form, "MatKhau", "Matkhau", "matKhau", "password");
                return (email, matKhau);
            }

            if (context.Request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
            {
                try
                {
                    using var doc = await JsonDocument.ParseAsync(context.Request.Body);
                    var root = doc.RootElement;
                    var email = LayGiaTriJson(root, "email", "taiKhoan", "taikhoan", "username");
                    var matKhau = LayGiaTriJson(root, "matKhau", "matkhau", "password");
                    return (email, matKhau);
                }
                catch
                {
                    return (null, null);
                }
            }

            return (null, null);
        }

        private static string? LayGiaTriForm(IFormCollection form, params string[] keys)
        {
            foreach (var key in keys)
            {
                if (form.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val.ToString()))
                {
                    return val.ToString().Trim();
                }
            }
            return null;
        }

        private static string? LayGiaTriJson(JsonElement root, params string[] keys)
        {
            if (root.ValueKind != JsonValueKind.Object) return null;

            foreach (var prop in root.EnumerateObject())
            {
                foreach (var key in keys)
                {
                    if (string.Equals(prop.Name, key, StringComparison.OrdinalIgnoreCase) &&
                        prop.Value.ValueKind == JsonValueKind.String)
                    {
                        var val = prop.Value.GetString();
                        if (!string.IsNullOrWhiteSpace(val)) return val.Trim();
                    }
                }
            }
            return null;
        }

        private string TaoJwtToken(string userId, string hoTen, string email, List<string> roles, int expireHours)
        {
            if (string.IsNullOrWhiteSpace(_appSettings.Secret))
            {
                throw new InvalidOperationException("Chưa cấu hình AppSettings:Secret trong ApiGateway/appsettings.json");
            }

            List<Claim> claims =
            [
                new(ClaimTypes.NameIdentifier, userId)
            ];

            if (!string.IsNullOrWhiteSpace(hoTen))
                claims.Add(new(ClaimTypes.Name, hoTen));

            if (!string.IsNullOrWhiteSpace(email))
                claims.Add(new(ClaimTypes.Email, email));

            foreach (var role in roles)
            {
                claims.Add(new(ClaimTypes.Role, role));
            }

            var key = Encoding.UTF8.GetBytes(_appSettings.Secret);
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _appSettings.Issuer,
                Audience = _appSettings.Audience,
                Expires = DateTime.UtcNow.AddHours(expireHours),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(securityToken);
        }

        private static object? LayThuocTinh(object obj, string name)
        {
            // DapperRow chỉ implement IDictionary<string, object> (generic), không implement IDictionary non-generic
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
