using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_Setting: mdlPublicAllListParameters
    {
        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
