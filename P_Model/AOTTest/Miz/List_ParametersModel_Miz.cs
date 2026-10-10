using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_Miz: mdlPublicAllListParameters
    {
        public Guid? SandaliRecordID { get; set; }

        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
