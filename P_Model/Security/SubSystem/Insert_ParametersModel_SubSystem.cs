 using System; 
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_SubSystem : mdlPublicAllSaveParameters 
    {
        [Required(ErrorMessage = " لطفا نام زیرسیستم را وارد نمایید. ")]
        public required string SubSystemName { set; get; }
    }
}

