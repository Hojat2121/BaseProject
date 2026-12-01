using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_AnbarKala: mdlPublicAllListParameters
    {
        public Guid? KalaRecordID { get; set; }

        public Guid? AnbarRecordID { get; set; }

        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
