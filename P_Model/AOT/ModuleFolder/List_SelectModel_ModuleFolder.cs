using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class List_SelectModel_ModuleFolder : mdlPublicAllList
    {
        public string? SqlSchema { get; set; }

        public string? FolderName { get; set; }

        public string? ModuleFolderEnName { get; set; }

        public string? ModuleFolderName { get; set; }

    }
}
