using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_ModuleFolder : mdlPublicAllSaveParameters
    {
        public string? SqlSchema { get; set; }

        public string? FolderName { get; set; }

        public string? ModuleFolderEnName { get; set; }

        public string? ModuleFolderName { get; set; }

    }
}
