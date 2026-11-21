using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_FactorItem: mdlPublicAllListParameters
    {
        public Guid? FactorRecordID { get; set; }

        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
