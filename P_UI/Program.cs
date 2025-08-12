using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// اگر کنترلرها تو اسمبلی جدا هستن، این خط رو اضافه کن:
builder.Services.AddControllers()
    .AddApplicationPart(Assembly.Load(new AssemblyName("P_Api"))) // نام اسمبلی پروژه API را وارد کن
    .AddControllersAsServices();  // اختیاری ولی توصیه میشه

// اضافه کردن سرویس‌هایی که در RequestContext استفاده شده‌اند
builder.Services.AddMemoryCache();                    // برای IMemoryCache
builder.Services.AddHttpContextAccessor();            // برای IHttpContextAccessor
builder.Services.AddDetection();                      // برای IDeviceService از پکیج Wangkanai

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Scoped service خودت
builder.Services.AddScoped<RequestContext>();

// رجیستر RequestContext و AuthorizationFilter
builder.Services.AddScoped<AuthorizationFilter>();

// ثبت فیلتر به صورت global
builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuthorizationFilter>();
});

// افزودن JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("CorsPolicy");

// احراز هویت و مجوز باید به این ترتیب باشند:
app.UseAuthentication();
app.UseAuthorization();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// برای SPA (مسیر fallback)
app.MapFallbackToFile("index.html");

app.Run();
