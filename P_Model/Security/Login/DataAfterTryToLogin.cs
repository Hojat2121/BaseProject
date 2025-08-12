using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model.Security.Login
{
    public class DataAfterTryToLogin
    {
        public Guid Access_token { set; get; }
        public Guid Refresh_token { set; get; }
        public string? CaptchaImageBase64 { set; get; }
        public string? CaptchaImageText { set; get; }
        public string? id { set; get; }
        public string? Mobile { set; get; }
        public string? Token { set; get; }
        public Int32 ResultTypeCode { set; get; }
        public Boolean IsSendSMS { set; get; }


        public Guid? NewToken { set; get; }

    }
}
