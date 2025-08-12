using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model.SfnSystemModels
{
    public class mdlAppSettingsJson
    {

        public required mdlConnectionStrings ConnectionStrings { get; set; }
        public required mdlSMSSetting SMSSetting { get; set; }
        public Boolean IsSendSMSDaily { get; set; }

    }

    public class mdlSMSSetting
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? SendNumber { get; set; }
    }

    public class mdlConnectionStrings
    {
        public string? DefaultConnectionString { get; set; }
        public string? DefaultConnectionStringWage { get; set; }


    }
}
