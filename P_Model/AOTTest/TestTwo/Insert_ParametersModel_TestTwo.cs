using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_TestTwo : mdlPublicAllSaveParameters
    {
        public Guid? ModuleFolderRecordID { get; set; }

        public string? TestTwoEnName { get; set; }

        public string? TestTwoName { get; set; }

    }
}
