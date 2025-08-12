 using System; 
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_CompanySetting : mdlPublicAllSaveParameters 
    { 
        public string _Description { set; get; } 
        public string CompanyLogo_SFNSmall { set; get; } 
        public string DefaultReportXML { set; get; } 
        [Required(ErrorMessage = " لطفا لوگو را وارد نمایید. ")]
        public string CompanyLogo { set; get; }
        public string CompanySettingName { set; get; } 
        [Required(ErrorMessage = " لطفا تلفن را وارد نمایید. ")]
        public string Tell { set; get; } 
        [Required(ErrorMessage = " لطفا فکس را وارد نمایید. ")]
        public string Fax { set; get; } 
        public string FormsColor { set; get; } 
        [Required(ErrorMessage = " لطفا آدرس را وارد نمایید. ")]
        public string Address { set; get; } 
        [Required(ErrorMessage = " لطفا مسیر پشتیبان گیری را وارد نمایید. ")]
        public string BackupPath { set; get; } 
        [Required(ErrorMessage = " لطفا تلگرام را وارد نمایید. ")]
        public string Telegram { set; get; } 
        [Required(ErrorMessage = " لطفا ایمیل را وارد نمایید. ")]
        public string Email { set; get; } 
        public Int32? ShowIndex { set; get; } 
        [Required(ErrorMessage = " لطفا بازه پشتیبان گیری را وارد نمایید. ")]
        public Int32? BackupDateLength { set; get; }


        public DateTime? DefaultWageYearDate { set; get; }
    }
}

