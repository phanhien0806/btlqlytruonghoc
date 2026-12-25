using ApiGateway;
using ApiGateway.Helpers;
using BLL;
using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// 2. Cấu hình AppSettings & xác thực JWT chặt chẽ (khớp Issuer, Audience, Secret với Backend API)
var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);

var appSettings = appSettingsSection.Get<AppSettings>()
    ?? throw new InvalidOperationException("Chưa cấu hình AppSettings trong appsettings.json");
var key = Encoding.UTF8.GetBytes(appSettings.Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer("Bearer", x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = appSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = appSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 3. Đăng ký Repository và Service phục vụ JwtMiddleware cấp JWT tại POST /api/token
builder.Services.AddScoped<INguoiDungRepository, NguoiDungRepository>();
builder.Services.AddScoped<INguoiDungService, NguoiDungService>();

// 4. HttpClient kết nối Backend API cho Swagger & Health Check
var downstreamBaseUrl = builder.Configuration["DownstreamApi:BaseUrl"] ?? "https://localhost:7176";
builder.Services.AddHttpClient("DownstreamApi", client =>
{
    client.BaseAddress = new Uri(downstreamBaseUrl.TrimEnd('/'));
    client.Timeout = TimeSpan.FromSeconds(30);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

// 5. Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// 6. Giao diện Swagger UI (chỉ trỏ tới các tài liệu /swagger-api/{role}/swagger.json)
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger-api/admin/swagger.json", "Admin - Quản trị viên");
        c.SwaggerEndpoint("/swagger-api/giaovien/swagger.json", "GiaoVien - Giáo viên");
        c.SwaggerEndpoint("/swagger-api/phuhuynh/swagger.json", "PhuHuynh - Phụ huynh");
        c.SwaggerEndpoint("/swagger-api/all/swagger.json", "Tất cả API (Gateway)");
        c.DocumentTitle = "QuanLyTruongHoc - ApiGateway";
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// 7. Middleware bảo mật & giám sát (CorrelationId, ClientId IP cho Rate Limit, Security Headers, Structured Logging)
app.UseMiddleware<GatewayObservabilityMiddleware>();

// 8. Middleware cấp phát JWT trực tiếp tại Gateway (POST /api/token)
app.UseMiddleware<JwtMiddleware>();

// 9. Trang gốc "/": tự chuyển về Swagger trong Development hoặc trả trạng thái Gateway
app.MapWhen(
    ctx => HttpMethods.IsGet(ctx.Request.Method) && ctx.Request.Path == "/",
    branch => branch.Run(async context =>
    {
        if (app.Environment.IsDevelopment())
        {
            context.Response.Redirect("/swagger");
            return;
        }

        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            service = "QuanLyTruongHoc ApiGateway (Ocelot)",
            status = "Running"
        });
    }));

// 10. Health Check endpoint: kiểm tra trạng thái Gateway và kết nối tới Backend API
app.MapWhen(
    ctx => HttpMethods.IsGet(ctx.Request.Method) && ctx.Request.Path == "/health",
    branch => branch.Run(async context =>
    {
        var httpClientFactory = context.RequestServices.GetRequiredService<IHttpClientFactory>();
        var apiReachable = false;
        try
        {
            var client = httpClientFactory.CreateClient("DownstreamApi");
            using var res = await client.GetAsync("/swagger/all/swagger.json");
            apiReachable = (int)res.StatusCode < 500;
        }
        catch
        {
            apiReachable = false;
        }

        context.Response.StatusCode = apiReachable
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new
        {
            status = apiReachable ? "Healthy" : "Unhealthy",
            service = "QuanLyTruongHoc ApiGateway (Ocelot)",
            downstreamApi = downstreamBaseUrl,
            downstreamReachable = apiReachable,
            timestampUtc = DateTime.UtcNow
        });
    }));

// 11. Proxy Swagger phân tách theo 3 vai trò (admin / giaovien / phuhuynh) và tổng hợp (all)
var allowedDocs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "admin", "giaovien", "phuhuynh", "all" };

app.MapWhen(
    ctx => HttpMethods.IsGet(ctx.Request.Method)
           && ctx.Request.Path.StartsWithSegments("/swagger-api", out var rest)
           && rest.Value != null
           && rest.Value.EndsWith("/swagger.json", StringComparison.OrdinalIgnoreCase),
    branch => branch.Run(async context =>
    {
        context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        context.Response.Headers["Pragma"] = "no-cache";

        var segments = context.Request.Path.Value!.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var docName = segments.Length >= 2 ? segments[1].ToLowerInvariant() : "all";
        if (!allowedDocs.Contains(docName))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        var httpClientFactory = context.RequestServices.GetRequiredService<IHttpClientFactory>();
        try
        {
            var client = httpClientFactory.CreateClient("DownstreamApi");
            using var res = await client.GetAsync($"/swagger/{docName}/swagger.json");
            if (!res.IsSuccessStatusCode)
            {
                context.Response.StatusCode = (int)res.StatusCode;
                await context.Response.WriteAsJsonAsync(new { message = $"Backend API trả về mã {(int)res.StatusCode}." });
                return;
            }

            var rawJson = await res.Content.ReadAsStringAsync();
            var doc = JsonNode.Parse(rawJson)?.AsObject();
            if (doc == null)
            {
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsync(rawJson);
                return;
            }

            if (doc["info"] is JsonObject info)
            {
                info["title"] = docName switch
                {
                    "admin" => "ApiGateway - Quyền Admin (Quản trị viên)",
                    "giaovien" => "ApiGateway - Quyền GiaoVien (Giáo viên)",
                    "phuhuynh" => "ApiGateway - Quyền PhuHuynh (Phụ huynh)",
                    _ => "ApiGateway - Tất cả API"
                };
                info["description"] = docName switch
                {
                    "admin" => "Ocelot Gateway + JWT + Rate Limit. Chỉ tài khoản vai trò [Admin] mới gọi được /api-admin/....",
                    "giaovien" => "Ocelot Gateway + JWT + Rate Limit. Chỉ tài khoản vai trò [GiaoVien] mới gọi được /api-giaovien/....",
                    "phuhuynh" => "Ocelot Gateway + JWT + Rate Limit. Chỉ tài khoản vai trò [PhuHuynh] mới gọi được /api-phuhuynh/....",
                    _ => "Ocelot Gateway + JWT + Rate Limit. Đăng nhập tại POST /api/token để lấy JWT rồi dán vào nút Authorize."
                };
            }

            var rewrittenPaths = new JsonObject();
            rewrittenPaths["/api/token"] = TaoSwaggerLoginPath();
            rewrittenPaths["/health"] = TaoSwaggerHealthPath();

            if (doc["paths"] is JsonObject oldPaths)
            {
                foreach (var kvp in oldPaths)
                {
                    if (kvp.Key.Equals("/api/NguoiDung/dang-nhap", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var newKey = MapDownstreamToUpstream(kvp.Key);
                    var clonedPath = kvp.Value?.DeepClone();

                    // Gỡ biểu tượng ổ khóa trên endpoint công khai dang-xuat
                    if (kvp.Key.Equals("/api/NguoiDung/dang-xuat", StringComparison.OrdinalIgnoreCase) &&
                        clonedPath is JsonObject pathObj &&
                        pathObj["post"] is JsonObject postOp)
                    {
                        postOp["security"] = new JsonArray();
                    }

                    rewrittenPaths[newKey] = clonedPath;
                }
            }

            doc["paths"] = rewrittenPaths;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(doc.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "Không thể tải Swagger {DocName} từ backend {DownstreamApi}", docName, downstreamBaseUrl);
            context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new
            {
                message = $"Không thể kết nối tới backend API tại {downstreamBaseUrl}. Hãy chạy đồng thời cả project API và ApiGateway."
            });
        }
    }));

// 12. Kích hoạt Ocelot Middleware ở cuối pipeline
await app.UseOcelot();
app.Run();

static string MapDownstreamToUpstream(string path)
{
    if (path.StartsWith("/api/NguoiDung/", StringComparison.OrdinalIgnoreCase))
        return "/api-nguoidung/" + path["/api/NguoiDung/".Length..];
    if (path.StartsWith("/api/Admin/", StringComparison.OrdinalIgnoreCase))
        return "/api-admin/" + path["/api/Admin/".Length..];
    if (path.StartsWith("/api/GiaoVien/", StringComparison.OrdinalIgnoreCase))
        return "/api-giaovien/" + path["/api/GiaoVien/".Length..];
    if (path.StartsWith("/api/PhuHuynh/", StringComparison.OrdinalIgnoreCase))
        return "/api-phuhuynh/" + path["/api/PhuHuynh/".Length..];
    return path;
}

static JsonObject TaoSwaggerLoginPath() =>
    JsonNode.Parse("""
    {
      "post": {
        "tags": ["Auth"],
        "summary": "Đăng nhập và cấp JWT Token",
        "security": [],
        "requestBody": {
          "required": true,
          "content": {
            "application/json": {
              "schema": {
                "type": "object",
                "properties": {
                  "email": { "type": "string" },
                  "matKhau": { "type": "string" }
                },
                "required": ["email", "matKhau"]
              }
            },
            "multipart/form-data": {
              "schema": {
                "type": "object",
                "properties": {
                  "Email": { "type": "string" },
                  "MatKhau": { "type": "string" }
                },
                "required": ["Email", "MatKhau"]
              }
            }
          }
        },
        "responses": {
          "200": { "description": "Đăng nhập thành công, trả về JWT token" },
          "401": { "description": "Email hoặc mật khẩu không chính xác" }
        }
      }
    }
    """)!.AsObject();

static JsonObject TaoSwaggerHealthPath() =>
    JsonNode.Parse("""
    {
      "get": {
        "tags": ["System"],
        "summary": "Health Check trạng thái ApiGateway và kết nối Backend API",
        "security": [],
        "responses": {
          "200": { "description": "Healthy - Gateway và Backend API hoạt động bình thường" },
          "503": { "description": "Unhealthy - Không kết nối được Backend API" }
        }
      }
    }
    """)!.AsObject();
