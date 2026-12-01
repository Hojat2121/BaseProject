using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_ParametersModel_UsersTestTwo: mdlPublicAllListParameters
    {
        public Guid? TestTwoRecordID { get; set; }

        public Guid? UsersRecordID { get; set; }

        public Guid? ModifyByRecordID { get; set; }

        public Guid? CreateByRecordID { get; set; }

    }
}
