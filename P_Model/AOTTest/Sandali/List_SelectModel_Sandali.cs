using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_Sandali : mdlPublicAllList
    {
        public string? DeliveryDate { get; set; }

        public string? SendDate { get; set; }

        public Guid? MizRecordID { get; set; }

        public string? MizName { get; set; }

        public string? SandaliEnName { get; set; }

        public string? SandaliName { get; set; }

    }
}
