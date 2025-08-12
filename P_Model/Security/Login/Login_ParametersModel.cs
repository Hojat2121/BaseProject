using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model.Security.Login
{
    public class Login_ParametersModel
    {
        public string? UserName { set; get; }
        public string? Password { set; get; }
        public string? SmsCode { set; get; }
        public Guid? FirstTokenId { set; get; }
        public string? BrowserFinger { set; get; }
        public string? LoginIP { set; get; }
        public int? LoginDeviceTypeCode { set; get; }
        public string? ClientCaptchaImageText { set; get; }
        public string? id { set; get; }
        public string? FavaUserRecordID { set; get; }
        public string? Code { set; get; }
        public string? SmsCodeOK { set; get; }

    }
}
