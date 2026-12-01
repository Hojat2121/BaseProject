using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_UsersTestTwo : mdlPublicAllSaveParameters
    {
        public Guid? TestTwoRecordID { get; set; }

        public Guid? UsersRecordID { get; set; }

        public string? UsersTestTwoEnName { get; set; }

        public string? UsersTestTwoName { get; set; }

    }
}
