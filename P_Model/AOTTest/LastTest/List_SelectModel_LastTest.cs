using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_LastTest : mdlPublicAllList
    {
        public string? ModuleFolderName { get; set; }

        public Guid? ModuleFolderRecordID { get; set; }

        public Guid? FilesRecordID { get; set; }

        public string? FilesName { get; set; }

        public string? LastTestName { get; set; }

        public string? LastTestEnName { get; set; }

    }
}
