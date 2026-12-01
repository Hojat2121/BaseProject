using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_TestTwo: mdlPublicAllListParameters
    {
        public Guid? ModuleFolderRecordID { get; set; }

        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
