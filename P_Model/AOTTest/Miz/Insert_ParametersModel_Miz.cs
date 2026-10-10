using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_Miz : mdlPublicAllSaveParameters
    {
        public Guid? SandaliRecordID { get; set; }

        public string? MizEnName { get; set; }

        public string? MizName { get; set; }

    }
}
