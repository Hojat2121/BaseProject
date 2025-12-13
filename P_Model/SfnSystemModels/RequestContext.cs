using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Security.Claims;
using Wangkanai.Detection.Services;

public class RequestContext
{
    public IHttpContextAccessor HttpContextAccessor { get; }
    public IDeviceService DeviceService { get; }
    public IMemoryCache Cache { get; }
    public IConfiguration Configuration { get; }

    public RequestContext(
        IHttpContextAccessor accessor,
        IDeviceService deviceService,
        IMemoryCache memoryCache,
        IConfiguration configuration)
    {
        HttpContextAccessor = accessor;
        DeviceService = deviceService;
        Cache = memoryCache;
        Configuration = configuration;
    }


    public string? JwtKey => Configuration["Jwt:Key"];
    public string? JwtIssuer => Configuration["Jwt:Issuer"];
    public string? JwtAudience => Configuration["Jwt:Audience"];

    public HttpContext? HttpContext => HttpContextAccessor.HttpContext;

    public string? IpAddress =>
        HttpContext?.Connection?.RemoteIpAddress?.ToString();

    public string? UserAgent =>
        HttpContext?.Request?.Headers.UserAgent.ToString();

    public string? Language =>
        HttpContext?.Request?.Headers["Accept-Language"].ToString().Split(',').FirstOrDefault() ?? CultureInfo.CurrentCulture.Name;

    public string? DeviceType => DeviceService?.Type.ToString() ?? "Unknown";

    //public string? UserId =>
    //    HttpContext?.User?.FindFirst("UserId")?.Value;

    public string? UserId =>
    HttpContext?.User?.FindFirst(claim =>
        claim.Type == "UserId" ||
        claim.Type == ClaimTypes.NameIdentifier ||
        claim.Type == "sub" ||
        claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    )?.Value;


    public string? UserName =>
        HttpContext?.User?.Identity?.Name;

    public bool IsAuthenticated =>
        HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public string? GetHeader(string key) =>
        HttpContext?.Request?.Headers[key];

    public T? GetCache<T>(string key)
    {
        Cache.TryGetValue<T>(key, out var value);
        return value;
    }

    public void SetCache<T>(string key, T value, TimeSpan? expiration = null)
    {
        var options = new MemoryCacheEntryOptions().SetSlidingExpiration(expiration ?? TimeSpan.FromMinutes(20));
        Cache.Set(key, value, options);
    }
}
