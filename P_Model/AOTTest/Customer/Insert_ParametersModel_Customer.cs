using System.ComponentModel.DataAnnotations;

namespace P_Model
{
    public class Insert_ParametersModel_Customer : mdlPublicAllSaveParameters
    {
        public string? CustomerEnName { get; set; }

        public string? CustomerName { get; set; }

    }
}
