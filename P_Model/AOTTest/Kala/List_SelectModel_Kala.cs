using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_Kala : mdlPublicAllList
    {
        public string? AnbarName { get; set; }

        public Guid? AnbarRecordID { get; set; }

        public string? KalaEnName { get; set; }

        public string? KalaName { get; set; }

    }
}
