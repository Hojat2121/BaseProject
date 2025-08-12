 using System; 
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_CallActionLog : mdlPublicAllSaveParameters 
    { 
        public string ResponseJson { set; get; } 
        public string RequestJson { set; get; } 
        public string CallActionLogEnName { set; get; } 
        public string CallActionLogName { set; get; } 
        [StringLength(maximumLength:50,ErrorMessage =" طول کاراکترهای نوع عملیات  باید بین 0 تا 50  باشد . ",MinimumLength =0)]
        public string ActionType { set; get; } 
        [StringLength(maximumLength:50,ErrorMessage =" طول کاراکترهای نام لاتین جدول  باید بین 0 تا 50  باشد . ",MinimumLength =0)]
        public string TableEnName { set; get; } 
        public string _Description { set; get; } 
        public Int32? FinalResultTypeCode { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public Boolean? IsActive { set; get; } 
    }
}

