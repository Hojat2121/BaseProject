using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_Miz : mdlPublicAllList
    {
        public Guid? SandaliRecordID { get; set; }

        public string? SandaliName { get; set; }

        public string? MizEnName { get; set; }

        public string? MizName { get; set; }

    }
}
