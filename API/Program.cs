using System.Text;
using BLL;
using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

// Cấu hình Swagger phân tách thành 4 trang theo từng quyền: Admin, GiaoVien, PhuHuynh và Tất cả API
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("admin", new OpenApiInfo
    {
        Title = "QuanLyTruongHoc API - Admin",
        Version = "v1",
        Description = "Các API dành riêng cho vai trò Admin (Quản trị viên). Yêu cầu JWT Role = Admin."
    });
    c.SwaggerDoc("giaovien", new OpenApiInfo
    {
        Title = "QuanLyTruongHoc API - Giáo Viên",
        Version = "v1",
        Description = "Các API dành riêng cho vai trò GiaoVien (Giáo viên). Yêu cầu JWT Role = GiaoVien."
    });
    c.SwaggerDoc("phuhuynh", new OpenApiInfo
    {
        Title = "QuanLyTruongHoc API - Phụ Huynh",
        Version = "v1",
        Description = "Các API dành riêng cho vai trò PhuHuynh (Phụ huynh). Yêu cầu JWT Role = PhuHuynh."
    });
    c.SwaggerDoc("all", new OpenApiInfo
    {
        Title = "QuanLyTruongHoc API - Tất cả",
        Version = "v1",
        Description = "Toàn bộ API của hệ thống Quản lý Trường học."
    });

    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        if (docName == "all") return true;

        apiDesc.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller);
        var isAllowAnonymous = apiDesc.ActionDescriptor.EndpointMetadata
            .OfType<Microsoft.AspNetCore.Authorization.IAllowAnonymous>()
            .Any();

        if (isAllowAnonymous) return true;

        return docName switch
        {
            "admin" => string.Equals(controller, "Admin", StringComparison.OrdinalIgnoreCase),
            "giaovien" => string.Equals(controller, "GiaoVien", StringComparison.OrdinalIgnoreCase),
            "phuhuynh" => string.Equals(controller, "PhuHuynh", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT Token (không cần gõ chữ Bearer phía trước)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Cấu hình xác thực JWT (khớp Issuer, Audience, SecretKey với ApiGateway)
var jwt = builder.Configuration.GetSection("Jwt");
var secretKey = jwt["SecretKey"]
    ?? throw new InvalidOperationException("Chưa cấu hình Jwt:SecretKey trong appsettings.json");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };

    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Đăng ký các Repository và Service
builder.Services.AddScoped<IHocSinhRepository, HocSinhRepository>();
builder.Services.AddScoped<IHocSinhService, HocSinhService>();
builder.Services.AddScoped<IDiemDanhRepository, DiemDanhRepository>();
builder.Services.AddScoped<IDiemDanhService, DiemDanhService>();
builder.Services.AddScoped<ILopHocRepository, LopHocRepository>();
builder.Services.AddScoped<ILopHocService, LopHocService>();
builder.Services.AddScoped<IDonXinNghiRepository, DonXinNghiRepository>();
builder.Services.AddScoped<IDonXinNghiService, DonXinNghiService>();
builder.Services.AddScoped<IKetQuaHocTapRepository, KetQuaHocTapRepository>();
builder.Services.AddScoped<IKetQuaHocTapService, KetQuaHocTapService>();
builder.Services.AddScoped<ILienLacRepository, LienLacRepository>();
builder.Services.AddScoped<ILienLacService, LienLacService>();
builder.Services.AddScoped<IBaoCaoRepository, BaoCaoRepository>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();
builder.Services.AddScoped<ISuKienRepository, SuKienRepository>();
builder.Services.AddScoped<ISuKienService, SuKienService>();
builder.Services.AddScoped<INguoiDungRepository, NguoiDungRepository>();
builder.Services.AddScoped<INguoiDungService, NguoiDungService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/admin/swagger.json", "Admin - Quản trị viên");
        c.SwaggerEndpoint("/swagger/giaovien/swagger.json", "GiaoVien - Giáo viên");
        c.SwaggerEndpoint("/swagger/phuhuynh/swagger.json", "PhuHuynh - Phụ huynh");
        c.SwaggerEndpoint("/swagger/all/swagger.json", "Tất cả API (Backend)");
        c.DocumentTitle = "QuanLyTruongHoc - Backend API";
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
