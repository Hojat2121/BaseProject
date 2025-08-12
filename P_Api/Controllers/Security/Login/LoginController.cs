using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using P_Model.Security.Login;
using P_Model.SfnSystemModels;
using P_Service.Security.Login;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Wangkanai.Detection.Services;
using static System.Collections.Specialized.BitVector32;

namespace P_Api.Controllers.Security.Login
{
    [ApiController]
    [Route("api/security/[controller]/[action]")]
    public class LoginController : ControllerBase
    {
        private readonly RequestContext _request;
        public LoginController(RequestContext request)
        {
            _request = request;
            LoginServiceObj = new LoginService(_request);
        }
        LoginService LoginServiceObj;


        [AllowAnonymous]
        [HttpPost]
        public async Task<mdlResponse<DataAfterTryToLogin>> Login([FromBody] Login_ParametersModel list_ParametersModel_Login)
        {
            mdlResponse<DataAfterTryToLogin> mdlResponseObj = await LoginServiceObj.Login(list_ParametersModel_Login);


            var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(6));



            if (mdlResponseObj.ResultTypeCode == 0)
            {

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, mdlResponseObj.SelectedList[0].ToString()),
                     new Claim("UserId", mdlResponseObj.SelectedList[0].NewToken.ToString())
                 };

                //var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);


                // اگر همچنان می‌خوای توکن JWT هم بسازی (مثلاً برای APIهای دیگر یا موبایل)، اینجا انجام بده
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_request.JwtKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                issuer: _request.JwtIssuer,
                audience: _request.JwtAudience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(7),
                    signingCredentials: creds
                );

                try
                {
                    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                    mdlResponseObj.SelectedList[0].Token = tokenString;
                }
                catch (Exception ex)
                {

                    var d = ex;
                }


     
            }

            return mdlResponseObj;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<mdlResponse<DataAfterTryToLogin>> getPageLoad_Info([FromBody] Login_ParametersModel list_ParametersModel_Login)
        {
              return  await LoginServiceObj.getPageLoad_Info(list_ParametersModel_Login);
        }
    }
}
