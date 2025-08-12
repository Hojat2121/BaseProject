 using System; 
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_SubSystem : mdlPublicAllSaveParameters 
    { 
        public string _Description { set; get; } 
        [Required(ErrorMessage = " لطفا نام زیرسیستم را وارد نمایید. ")]
        public string SubSystemName { set; get; }
        public Int32? ShowIndex { set; get; } 
    }
}

