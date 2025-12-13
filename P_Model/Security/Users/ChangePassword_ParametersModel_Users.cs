using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P_Model
{
    public class ChangePassword_ParametersModel_Users : mdlPublicAllSaveParameters
    {

        [Required(ErrorMessage = " لطفا رمز قبلی را وارد نمایید. ")]
        public string? OldPassword { set; get; }

        [Required(ErrorMessage = " لطفا رمز جدید را وارد نمایید. ")]
        public string? NewPassword1 { set; get; }

        [Required(ErrorMessage = " لطفا تکرار رمز جدید را وارد نمایید. ")]
        public string? NewPassword2 { set; get; }

    }
}
