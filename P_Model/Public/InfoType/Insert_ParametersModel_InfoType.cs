using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Insert_ParametersModel_InfoType : mdlPublicAllSaveParameters
    {
        [Required(ErrorMessage = " لطفا نام انواع داده های عمومی را وارد نمایید. ")]
        public string? InfoTypeName { set; get; }
        [Required(ErrorMessage = " لطفا نام لاتین را وارد نمایید. ")]
        public string? EnName { set; get; }
    }
}

