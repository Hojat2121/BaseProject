using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_LastTest : mdlPublicAllSaveParameters
    {
        public Guid? ModuleFolderRecordID { get; set; }

        public Guid? FilesRecordID { get; set; }

        public string? LastTestName { get; set; }

        public string? LastTestEnName { get; set; }

    }
}
