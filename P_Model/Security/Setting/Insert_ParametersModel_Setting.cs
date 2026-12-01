using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_Setting : mdlPublicAllSaveParameters
    {
        public string? ConnectionString { get; set; }

        public string? ProjectFolder { get; set; }

        public string? SettingEnName { get; set; }

        public string? SettingName { get; set; }

    }
}
