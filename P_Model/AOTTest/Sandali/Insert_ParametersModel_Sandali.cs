using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_Sandali : mdlPublicAllSaveParameters
    {
        public string? DeliveryDate { get; set; }

        public string? SendDate { get; set; }

        public Guid? MizRecordID { get; set; }

        public string? SandaliEnName { get; set; }

        public string? SandaliName { get; set; }

    }
}
