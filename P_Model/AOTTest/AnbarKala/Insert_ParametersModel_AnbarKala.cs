using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_AnbarKala : mdlPublicAllSaveParameters
    {
        public Guid? KalaRecordID { get; set; }

        public Guid? AnbarRecordID { get; set; }

        public string? AnbarKalaEnName { get; set; }

        public string? AnbarKalaName { get; set; }

    }
}
