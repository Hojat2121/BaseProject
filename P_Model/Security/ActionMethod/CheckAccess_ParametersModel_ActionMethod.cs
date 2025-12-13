using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model
{
    public class CheckAccess_ParametersModel_ActionMethod
    {
        public Guid TokenId { set; get; }
        public string? ControllerName { set; get; }
        public string? ActionName { set; get; }
        public string? MethodTitle { set; get; }
        public Boolean IsRefreshToken { set; get; }

    }
}
