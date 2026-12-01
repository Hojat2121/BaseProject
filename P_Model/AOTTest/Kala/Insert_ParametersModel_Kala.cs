using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_Kala : mdlPublicAllSaveParameters
    {
        public Guid? AnbarRecordID { get; set; }

        public string? KalaEnName { get; set; }

        public string? KalaName { get; set; }

    }
}
