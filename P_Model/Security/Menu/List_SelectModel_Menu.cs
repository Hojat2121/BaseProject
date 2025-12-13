 using System; 
namespace P_Model
{ 
   public class List_SelectModel_Menu : mdlPublicAllList
    { 
        public Guid? ActionMethodRecordID { set; get; }
        public Guid? ParentMenuRecordID { set; get; } 
        public Guid? SubSystemRecordID { set; get; } 
        public string? ActionMethodName { set; get; } 
        public string? ParentMenuName { set; get; } 
        public string? SubSystemName { set; get; } 
        public string? MenuName { set; get; } 
        public string? ComponentName { set; get; } 
        public string? ModalTitle { set; get; } 
        public string? NotShowParts { set; get; } 
        public string? Icon { set; get; } 
        public string? FullMenuName { set; get; }
        public string? MenuFilterName { set; get; }

        public Boolean? IsShowInTab { set; get; }
        public string? MainModelstr { set; get; }


    }
}

