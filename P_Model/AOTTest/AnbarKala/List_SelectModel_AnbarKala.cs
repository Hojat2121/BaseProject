using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_AnbarKala : mdlPublicAllList
    {
        public Guid? KalaRecordID { get; set; }

        public string? KalaName { get; set; }

        public string? AnbarName { get; set; }

        public Guid? AnbarRecordID { get; set; }

        public string? AnbarKalaEnName { get; set; }

        public string? AnbarKalaName { get; set; }

    }
}
