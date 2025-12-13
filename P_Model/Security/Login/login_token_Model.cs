using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model.Security.Login
{
    public class login_token_Model
    {
        public Guid? access_token { set; get; }

        public string? ActionMethodName { set; get; }

        public Boolean IsAdmin { set; get; }
        public string? tokenString { set; get; }
        
    }
}
