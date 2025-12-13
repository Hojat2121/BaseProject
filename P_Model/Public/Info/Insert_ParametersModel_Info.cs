using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Insert_ParametersModel_Info : mdlPublicAllSaveParameters
    {
        [Required(ErrorMessage = " لطفا نام انواع داده های عمومی را وارد نمایید. ")]
        public Guid? InfoTypeRecordID { set; get; }
        [Required(ErrorMessage = " لطفا نام داده های عمومی را وارد نمایید. ")]
        public string? InfoName { set; get; }
        public string? InfoEnName { set; get; }
    }
}

