using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_Menu : mdlPublicAllSaveParameters 
    { 
        public Guid? ActionMethodRecordID { set; get; } 
        public Guid? ParentMenuRecordID { set; get; } 
        public Guid? SubSystemRecordID { set; get; } 
        public string Icon { set; get; } 
        [Required(ErrorMessage = " لطفا نام منو را وارد نمایید. ")]
        public string MenuName { set; get; }
        public string ComponentName { set; get; } 
        public string ModalTitle { set; get; } 
        public string _Description { set; get; } 
        public string NotShowParts { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public string MenuFilterName { set; get; }
    }
}

