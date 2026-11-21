using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_FactorItem : mdlPublicAllList
    {
        public Guid? FactorRecordID { get; set; }

        public string? FactorName { get; set; }

        public string? FactorItemEnName { get; set; }

        public string? FactorItemName { get; set; }

    }
}
