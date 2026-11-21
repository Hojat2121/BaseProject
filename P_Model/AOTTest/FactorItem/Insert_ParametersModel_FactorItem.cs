using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_FactorItem : mdlPublicAllSaveParameters
    {
        public Guid? FactorRecordID { get; set; }

        public string? FactorItemEnName { get; set; }

        public string? FactorItemName { get; set; }

    }
}
