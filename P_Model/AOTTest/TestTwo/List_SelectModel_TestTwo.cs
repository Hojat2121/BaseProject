using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_TestTwo : mdlPublicAllList
    {
        public Guid? ModuleFolderRecordID { get; set; }

        public string? ModuleFolderName { get; set; }

        public string? TestTwoEnName { get; set; }

        public string? TestTwoName { get; set; }

    }
}
