using System.Text;
using BackEnd.Data;
using BackEnd.Repositories;
using BackEnd.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

var key = builder.Configuration["Jwt:Key"];

if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
{
    throw new InvalidOperationException("Jwt:Key thiếu hoặc ngắn hơn 32 byte.");
}
//Đăng ký Authentication
builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // sử dụng JWT Bearer Authentication.
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>  //AddJwtBearer() đăng ký bộ xử lý JWT Bearer.
{
    option.TokenValidationParameters = new TokenValidationParameters  //TokenValidationParameters quy định các điều kiện để kiểm tra Token.
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,  //Audience là đối tượng mà Token được phát hành cho.
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true, //kiểm tra thời hạn của Token.
        ValidateIssuerSigningKey = true, //kiểm tra chữ ký token
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});
builder.Services.AddAuthorization(); //đăng ký dịch vụ phân quyền (Authorization) vào Dependency Injection (DI) của ASP.NET Core.
builder.Services.AddOpenApi();
//Kết nối với db
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PassWordService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();//Đọc và xác thực JWT Token từ request.
app.UseAuthorization();
app.MapControllers();

app.Run();
